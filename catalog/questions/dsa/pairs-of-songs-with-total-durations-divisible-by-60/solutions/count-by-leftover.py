def num_pairs_divisible_by60(time: list[int]) -> int:
    counts = [0] * 60  # counts[s]: earlier songs that are s seconds past a whole minute
    total = 0
    for length in time:
        leftover = length % 60
        partner = (60 - leftover) % 60  # the last % 60 turns 60 into 0
        found = counts[partner]
        total += found
        counts[leftover] += 1  # after the lookup, so a song never pairs with itself
    return total
