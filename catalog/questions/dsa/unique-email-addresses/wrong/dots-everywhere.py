def num_unique_emails(emails: list[str]) -> int:
    seen = set()
    for email in emails:
        email = email.replace(".", "")
        local, domain = email.split("@")
        seen.add(local.split("+", 1)[0] + "@" + domain)
    return len(seen)
