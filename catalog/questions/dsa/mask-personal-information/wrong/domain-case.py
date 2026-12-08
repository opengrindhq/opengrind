def mask_personal_info(s: str) -> str:
    # Wrong on purpose: lowercases the name but leaves the domain as typed.
    if "@" in s:
        name, domain = s.split("@")
        name = name.lower()
        return name[0] + "*****" + name[-1] + "@" + domain
    digits = "".join(ch for ch in s if ch.isdigit())
    prefix = "+" + "*" * (len(digits) - 10) + "-" if len(digits) > 10 else ""
    return prefix + "***-***-" + digits[-4:]
