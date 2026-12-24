def num_unique_emails(emails: list[str]) -> int:
    seen = set()
    for email in emails:
        local, domain = email.split("@")
        before_plus = local
        if "+" in local:
            before_plus = local[: local.rfind("+")]
        name = before_plus.replace(".", "")
        mailbox = name + "@" + domain
        seen.add(mailbox)
    return len(seen)
