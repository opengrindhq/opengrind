def parse_accept_language(header: str) -> list[str]:
    entries = []
    for part in header.split(','):
        part = part.strip()
        tag, sep, rest = part.partition(';')
        weight = float(rest[2:]) if sep else 1.0  # no weight written means 1
        if weight > 0:
            entries.append((weight, tag))
    # Stable, even with reverse=True: entries with equal weights keep their header order.
    entries.sort(key=lambda e: e[0], reverse=True)
    out = [tag for _, tag in entries]
    return out
