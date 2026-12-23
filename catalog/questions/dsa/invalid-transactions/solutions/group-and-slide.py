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
        # The window, group[lo] up to but not including group[hi], holds every record within 60 minutes of this one.
        city_count = {}
        lo = hi = 0
        for record in group:
            time, city, idx = record[1], record[3], record[4]
            earliest, latest = time - 60, time + 60
            while hi < len(group) and group[hi][1] <= latest:
                c = group[hi][3]
                city_count[c] = city_count.get(c, 0) + 1
                hi += 1
            while group[lo][1] < earliest:
                c = group[lo][3]
                city_count[c] -= 1
                lo += 1
            in_window = hi - lo
            same_city = city_count[city]
            others = in_window - same_city
            if others > 0:
                flagged.add(idx)
    return [transactions[i] for i in sorted(flagged)]
