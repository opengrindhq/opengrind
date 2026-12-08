def invalid_transactions(transactions: list[str]) -> list[str]:
    rows = [text.split(",") for text in transactions]
    out = []
    for i, (name, time, amount, city) in enumerate(rows):
        bad = int(amount) > 1000
        for j, (other_name, other_time, _, other_city) in enumerate(rows):
            if j != i and other_name == name and other_city != city and abs(int(other_time) - int(time)) <= 60:
                bad = True
                break
        if bad:
            out.append(transactions[i])
    return out
