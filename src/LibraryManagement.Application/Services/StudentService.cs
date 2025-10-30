using AutoMapper;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Services.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services;

public class StudentService : IBaseService<StudentDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public StudentService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<StudentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Students.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : _mapper.Map<StudentDto>(entity);
    }

    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _uow.Students.GetAllAsync(cancellationToken);
        return entities.Select(_mapper.Map<StudentDto>).ToList();
    }

    public async Task<int> CreateAsync(StudentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Student>(dto);
        await _uow.Students.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(int id, StudentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Students.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException("Student not found");
        _mapper.Map(dto, entity);
        _uow.Students.Update(entity);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Students.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException("Student not found");
        _uow.Students.Remove(entity);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}


