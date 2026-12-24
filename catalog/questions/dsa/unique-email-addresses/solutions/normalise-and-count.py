def num_unique_emails(emails: list[str]) -> int:
    seen = set()
    for email in emails:
        local, domain = email.split("@")
        before_plus = local.split("+", 1)[0]  # cut at the first plus, not the last
        name = before_plus.replace(".", "")
        mailbox = name + "@" + domain  # the domain keeps its dots
        seen.add(mailbox)  # a mailbox already in the set changes nothing
    return len(seen)
