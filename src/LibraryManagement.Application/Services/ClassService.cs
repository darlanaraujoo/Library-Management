using AutoMapper;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Services.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services;

public class ClassService : IBaseService<ClassDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ClassService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ClassDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Classes.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : _mapper.Map<ClassDto>(entity);
    }

    public async Task<IReadOnlyList<ClassDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _uow.Classes.GetAllAsync(cancellationToken);
        return entities.Select(_mapper.Map<ClassDto>).ToList();
    }

    public async Task<int> CreateAsync(ClassDto dto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Class>(dto);
        await _uow.Classes.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(int id, ClassDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Classes.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException("Class not found");
        _mapper.Map(dto, entity);
        _uow.Classes.Update(entity);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Classes.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException("Class not found");
        _uow.Classes.Remove(entity);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}


