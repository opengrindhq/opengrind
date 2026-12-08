def invalid_transactions(transactions: list[str]) -> list[str]:
    rows = []
    for idx, text in enumerate(transactions):
        name, time, amount, city = text.split(",")
        rows.append((name, int(time), int(amount), city, idx))
    flagged = set()
    by_name = {}
    for row in rows:
        if row[2] > 1000:
            flagged.add(row[4])
        by_name.setdefault(row[0], []).append(row)
    for group in by_name.values():
        group.sort(key=lambda row: row[1])
        # The window holds every record within 60 minutes of the current one, counted by city.
        city_count = {}
        lo = hi = 0
        for row in group:
            time, city = row[1], row[3]
            while hi < len(group) and group[hi][1] <= time + 60:
                c = group[hi][3]
                city_count[c] = city_count.get(c, 0) + 1
                hi += 1
            while group[lo][1] < time - 60:
                c = group[lo][3]
                city_count[c] -= 1
                lo += 1
            if (hi - lo) - city_count[city] > 0:
                flagged.add(row[4])
    return [transactions[i] for i in sorted(flagged)]
