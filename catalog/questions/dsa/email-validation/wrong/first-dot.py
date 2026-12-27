def validate_email(email: str) -> str:
    # Wrong on purpose: takes the first dot of the address, not the final one.
    ats = 0
    for ch in email:
        if ch == '@':
            ats += 1
    if ats != 1:
        return 'Rejected'
    at = email.index('@')
    if at == 0 or at == len(email) - 1:
        return 'Rejected'
    dot = email.find('.')
    if dot < at:
        return 'Rejected'
    after = len(email) - dot - 1
    if after < 2:
        return 'Rejected'
    return 'Accepted'
