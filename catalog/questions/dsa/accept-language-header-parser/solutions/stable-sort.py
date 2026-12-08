def parse_accept_language(header: str) -> list[str]:
    entries = []
    for part in header.split(','):
        part = part.strip()
        tag, sep, rest = part.partition(';')
        weight = float(rest[2:]) if sep else 1.0
        if weight > 0:
            entries.append((weight, tag))
    entries.sort(key=lambda e: e[0], reverse=True)
    return [tag for _, tag in entries]
