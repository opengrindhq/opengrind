def count_complete_day_pairs(hours: list[int]) -> int:
    seen = [0] * 24  # seen[r]: earlier entries that are r hours past a whole day
    pairs = 0
    for h in hours:
        leftover = h % 24
        partner = (24 - leftover) % 24  # the last % 24 turns 24 into 0
        found = seen[partner]
        pairs += found
        seen[leftover] += 1  # after the lookup, so an entry never pairs with itself
    return pairs
