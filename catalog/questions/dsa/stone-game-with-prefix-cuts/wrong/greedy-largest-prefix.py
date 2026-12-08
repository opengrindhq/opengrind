def score_difference(stones: list[int]) -> int:
    # Wrong on purpose: each player takes the leftmost stones with the largest sum, ignoring what follows.
    row = list(stones)
    diff = 0
    sign = 1
    while len(row) > 1:
        take = max(range(2, len(row) + 1), key=lambda x: sum(row[:x]))
        gain = sum(row[:take])
        diff += sign * gain
        row = [gain] + row[take:]
        sign = -sign
    return diff
