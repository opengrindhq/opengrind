def subdomain_visits(cpdomains: list[str]) -> list[str]:
    totals: dict[str, int] = {}
    for record in cpdomains:
        count_text, domain = record.split()
        count = int(count_text)
        starts = [0] + [i + 1 for i, ch in enumerate(domain) if ch == "."]
        for start in starts:
            name = domain[start:]
            before = totals.get(name, 0)
            totals[name] = before + count
    return [f"{total} {name}" for name, total in totals.items()]
