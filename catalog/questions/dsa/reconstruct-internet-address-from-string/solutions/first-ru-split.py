def rebuild_address(s: str) -> str:
    protocol = "http" if s.startswith("http") else "ftp"
    rest = s[len(protocol):]
    cut = rest.find("ru", 1)
    domain = rest[:cut]
    context = rest[cut + 2:]
    address = protocol + "://" + domain + ".ru"
    if context:
        address += "/" + context
    return address
