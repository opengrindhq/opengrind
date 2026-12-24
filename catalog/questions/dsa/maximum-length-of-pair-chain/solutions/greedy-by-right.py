def find_longest_chain(pairs: list[list[int]]) -> int:
    ordered = sorted(pairs, key=lambda p: p[1])
    chain = 0
    last_end = float("-inf")  # nothing is taken yet, so nothing is in the way
    for left, right in ordered:
        # Every taken pair ends by last_end, so one comparison is enough.
        if left > last_end:
            chain += 1
            last_end = right
    return chain
