def score_difference(stones: list[int]) -> int:
    # Wrong on purpose: each player takes the leftmost stones with the largest sum, ignoring what follows.
    row = list(stones)
    diff = 0
    sign = 1
    while len(row) > 1:
        offers = [sum(row[:x]) for x in range(2, len(row) + 1)]
        gain = max(offers)
        take = offers.index(gain) + 2
        diff += sign * gain
        row = [gain] + row[take:]
        merged = len(stones) - len(row)  # the last original stone inside the merged one
        sign = -sign
    return diff
