def subdomain_visits(cpdomains: list[str]) -> list[str]:
    names: list[str] = []  # in the order they first appear
    totals: list[int] = []  # totals[place] belongs to names[place]
    for record in cpdomains:
        count_text, domain = record.split()
        count = int(count_text)
        starts = [0] + [i + 1 for i, ch in enumerate(domain) if ch == "."]
        for start in starts:
            name = domain[start:]
            place = 0
            while place < len(names) and names[place] != name:
                place += 1
            if place == len(names):
                names.append(name)
                totals.append(0)
            before = totals[place]
            totals[place] = before + count
    return [f"{total} {name}" for name, total in zip(names, totals)]
