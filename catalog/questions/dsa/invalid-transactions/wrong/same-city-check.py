def invalid_transactions(transactions: list[str]) -> list[str]:
    # Wrong on purpose: the city rule is forgotten, so any same-name record within an hour counts.
    rows = [text.split(",") for text in transactions]
    out = []
    for i, (name, time, amount, _) in enumerate(rows):
        bad = int(amount) > 1000
        for j, (other_name, other_time, _, _) in enumerate(rows):
            if j != i and other_name == name and abs(int(other_time) - int(time)) <= 60:
                bad = True
                break
        if bad:
            out.append(transactions[i])
    return out
