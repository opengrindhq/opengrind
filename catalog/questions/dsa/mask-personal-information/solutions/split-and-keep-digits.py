def mask_personal_info(s: str) -> str:
    if "@" in s:
        name, domain = s.lower().split("@")  # lowercase first, so the domain changes too
        return name[0] + "*****" + name[-1] + "@" + domain
    digits = "".join(ch for ch in s if ch.isdigit())
    code_length = len(digits) - 10  # the digits in front of the local number
    prefix = "+" + "*" * code_length + "-" if code_length > 0 else ""
    return prefix + "***-***-" + digits[-4:]
