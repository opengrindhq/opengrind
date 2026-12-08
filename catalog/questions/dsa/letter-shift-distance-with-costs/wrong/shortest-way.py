def shift_distance(s: str, t: str, next_cost: list[int], previous_cost: list[int]) -> int:
    total = 0
    for x, y in zip(s, t):
        a, b = ord(x) - 97, ord(y) - 97
        forward = (b - a) % 26
        backward = (a - b) % 26
        # Wrong on purpose: takes the way round with fewer shifts, whatever those shifts cost.
        if forward <= backward:
            total += sum(next_cost[(a + i) % 26] for i in range(forward))
        else:
            total += sum(previous_cost[(a - i) % 26] for i in range(backward))
    return total
