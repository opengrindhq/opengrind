def accounts_merge(accounts):
    # Wrong on purpose: each account joins the first group it shares an email with. An account that links
    # two groups never joins the second one.
    groups = []
    for account in accounts:
        name, emails = account[0], set(account[1:])
        for group in groups:
            if group[0] == name and group[1] & emails:
                group[1] |= emails
                break
        else:
            groups.append([name, emails])
    return [[name] + sorted(emails) for name, emails in groups]
