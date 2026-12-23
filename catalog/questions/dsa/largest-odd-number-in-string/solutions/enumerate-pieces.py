def largest_odd_number(num: str) -> str:
    best = ""
    n = len(num)
    for i in range(n):
        for j in range(i + 1, n + 1):
            piece = num[i:j]
            if piece[-1] not in "13579":
                continue
            value = piece.lstrip("0")  # without leading zeros, longer means larger
            best_value = best.lstrip("0")
            if (len(value), value) > (len(best_value), best_value):
                best = piece
    return best
