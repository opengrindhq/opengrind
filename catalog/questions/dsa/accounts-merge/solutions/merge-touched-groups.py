def accounts_merge(accounts: list[list[str]]) -> list[list[str]]:
    owner = {}
    groups = []
    for account in accounts:
        emails = set(account[1:])
        for email in emails:
            owner[email] = account[0]
        # Every group that shares an email with this account is the same person.
        touched = [group for group in groups if not emails.isdisjoint(group)]
        apart = [group for group in groups if emails.isdisjoint(group)]
        merged = emails.union(*touched)
        groups = apart + [merged]
    return [[owner[min(group)]] + sorted(group) for group in groups]
