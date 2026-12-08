def accounts_merge(accounts):
    # Wrong on purpose: every account with the same name is treated as one person.
    people = {}
    for account in accounts:
        people.setdefault(account[0], set()).update(account[1:])
    return [[name] + sorted(emails) for name, emails in people.items()]
