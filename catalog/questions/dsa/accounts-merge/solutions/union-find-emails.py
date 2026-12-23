def accounts_merge(accounts: list[list[str]]) -> list[list[str]]:
    parent = {}
    owner = {}

    def find(email):
        while parent[email] != email:
            parent[email] = parent[parent[email]]
            email = parent[email]
        return email

    for account in accounts:
        for email in account[1:]:
            owner[email] = account[0]
            parent.setdefault(email, email)
            first = find(account[1])
            other = find(email)
            if first != other:
                parent[other] = first
    groups = {}
    for member in parent:
        groups.setdefault(find(member), []).append(member)
    return [[owner[root]] + sorted(emails) for root, emails in groups.items()]
