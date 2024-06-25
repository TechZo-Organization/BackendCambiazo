namespace Backend.Profiles.Interfaces.REST.Resources;

public record ProfileResource(int Id, string FullName, string Email, int Phone, string Photo, int MembershipId);