namespace MiniJira.Api;

public class ForbiddenException(string message) : Exception(message);
