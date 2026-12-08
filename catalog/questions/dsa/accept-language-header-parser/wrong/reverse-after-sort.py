def parse_accept_language(header: str) -> list[str]:
    # Wrong on purpose: sorts ascending, then reverses, which also reverses the order of ties.
    entries = []
    for part in header.split(','):
        part = part.strip()
        tag, sep, rest = part.partition(';')
        weight = float(rest[2:]) if sep else 1.0
        if weight > 0:
            entries.append((weight, tag))
    entries.sort(key=lambda e: e[0])
    entries.reverse()
    return [tag for _, tag in entries]
