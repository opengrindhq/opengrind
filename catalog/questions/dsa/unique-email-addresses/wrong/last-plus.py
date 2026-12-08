def num_unique_emails(emails: list[str]) -> int:
    seen = set()
    for email in emails:
        local, domain = email.split("@")
        if "+" in local:
            local = local[: local.rfind("+")]
        seen.add(local.replace(".", "") + "@" + domain)
    return len(seen)
