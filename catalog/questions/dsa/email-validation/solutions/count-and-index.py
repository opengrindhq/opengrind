def validate_email(email: str) -> str:
    if email.count('@') != 1:
        return 'Rejected'
    at = email.index('@')
    if at == 0 or at == len(email) - 1:
        return 'Rejected'
    dot = email.rfind('.')
    if dot < at:
        return 'Rejected'
    if len(email) - dot - 1 < 2:
        return 'Rejected'
    return 'Accepted'
