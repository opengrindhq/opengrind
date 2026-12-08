def validate_email(email: str) -> str:
    # Wrong on purpose: looks for a dot anywhere, not only after the @.
    if email.count('@') != 1 or email.startswith('@') or email.endswith('@'):
        return 'Rejected'
    if '.' not in email:
        return 'Rejected'
    if len(email) - email.rfind('.') - 1 < 2:
        return 'Rejected'
    return 'Accepted'
