def validate_email(email: str) -> str:
    # Wrong on purpose: looks for a dot anywhere, not only after the @.
    ats = 0
    for ch in email:
        if ch == '@':
            ats += 1
    if ats != 1:
        return 'Rejected'
    at = email.index('@')
    if at == 0 or at == len(email) - 1:
        return 'Rejected'
    dot = email.rfind('.')
    if dot == -1:
        return 'Rejected'
    after = len(email) - dot - 1
    if after < 2:
        return 'Rejected'
    return 'Accepted'
