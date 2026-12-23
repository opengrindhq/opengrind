def invalid_transactions(transactions: list[str]) -> list[str]:
    rows = []
    for text in transactions:
        name, time, amount, city = text.split(",")
        rows.append((name, int(time), int(amount), city))
    out = []
    for i, (name, time, amount, city) in enumerate(rows):
        bad = amount > 1000
        for j, (other_name, other_time, _, other_city) in enumerate(rows):
            if j == i:
                continue
            gap = abs(other_time - time)
            clash = other_name == name and other_city != city and gap <= 60
            if clash:
                bad = True
                break
        if bad:
            out.append(transactions[i])
    return out
