def find_longest_chain(pairs: list[list[int]]) -> int:
    chain = 0
    last_end = float("-inf")
    for left, right in sorted(pairs, key=lambda p: p[1]):
        if left >= last_end:
            chain += 1
            last_end = right
    return chain
