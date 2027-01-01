def count_complete_day_pairs(hours: list[int]) -> int:
    counts = [0] * 24  # counts[r]: earlier tasks that are r hours past a whole day
    pairs = 0
    for length in hours:
        leftover = length % 24
        partner = (24 - leftover) % 24  # the last % 24 turns 24 into 0
        found = counts[partner]
        pairs += found
        counts[leftover] += 1  # after the lookup, so a task never pairs with itself
    return pairs
