def poor_pigs(buckets: int, minutes_to_die: int, minutes_to_test: int) -> int:
    rounds = minutes_to_test // minutes_to_die
    states = rounds + 1
    pigs = 1
    total = states
    while total < buckets:
        total *= states
        pigs += 1
    return pigs
