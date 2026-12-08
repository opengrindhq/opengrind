def num_unique_emails(emails: list[str]) -> int:
    seen = set()
    for email in emails:
        local, domain = email.split("@")
        local = local.split("+", 1)[0].replace(".", "")
        seen.add(local + "@" + domain)
    return len(seen)
