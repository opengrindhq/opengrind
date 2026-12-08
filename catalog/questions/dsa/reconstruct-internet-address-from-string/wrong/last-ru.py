def rebuild_address(s: str) -> str:
    # Wrong on purpose: cuts at the last ru, so a domain that contains ru is cut too late.
    protocol = "http" if s.startswith("http") else "ftp"
    rest = s[len(protocol):]
    cut = rest.rfind("ru")
    domain = rest[:cut]
    context = rest[cut + 2:]
    address = protocol + "://" + domain + ".ru"
    if context:
        address += "/" + context
    return address
