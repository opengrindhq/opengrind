def parse_accept_language(header: str) -> list[str]:
    # Wrong on purpose: sorts lowest weight first, then reverses, which also reverses the order of ties.
    entries = []
    for part in header.split(','):
        part = part.strip()
        tag, sep, rest = part.partition(';')
        weight = float(rest[2:]) if sep else 1.0
        if weight > 0:
            entries.append((weight, tag))
    lowest_first = sorted(entries, key=lambda e: e[0])
    reversed_entries = lowest_first[::-1]
    out = [tag for _, tag in reversed_entries]
    return out
