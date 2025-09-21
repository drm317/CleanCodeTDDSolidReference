using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Infrastructure.Repositories;

public class InMemoryMemberRepository : IMemberRepository
{
    private readonly Dictionary<string, Member> _members = new();

    public Task<Member?> GetByIdAsync(string id)
    {
        _members.TryGetValue(id, out var member);
        return Task.FromResult(member);
    }

    public Task<IEnumerable<Member>> GetAllAsync()
    {
        return Task.FromResult(_members.Values.AsEnumerable());
    }

    public Task AddAsync(Member member)
    {
        if (_members.ContainsKey(member.Id))
            throw new InvalidOperationException($"Member with ID {member.Id} already exists");

        _members[member.Id] = member;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Member member)
    {
        if (!_members.ContainsKey(member.Id))
            throw new InvalidOperationException($"Member with ID {member.Id} not found");

        _members[member.Id] = member;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _members.Remove(id);
        return Task.CompletedTask;
    }
}