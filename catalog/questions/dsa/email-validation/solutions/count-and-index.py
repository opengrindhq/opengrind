def validate_email(email: str) -> str:
    ats = 0
    for ch in email:
        if ch == '@':
            ats += 1
    if ats != 1:
        return 'Rejected'
    at = email.index('@')
    if at == 0 or at == len(email) - 1:
        return 'Rejected'
    dot = email.rfind('.')  # the final dot, or -1 when there is none
    if dot < at:
        return 'Rejected'  # every other dot is even earlier
    after = len(email) - dot - 1
    if after < 2:
        return 'Rejected'
    return 'Accepted'
