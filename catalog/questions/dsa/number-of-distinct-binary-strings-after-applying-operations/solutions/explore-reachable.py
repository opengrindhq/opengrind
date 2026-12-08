def count_reachable(s: str, k: int) -> int:
    n = len(s)
    start = int(s, 2)
    # The bit for string position j is bit n - 1 - j of the integer.
    masks = [((1 << k) - 1) << (n - k - i) for i in range(n - k + 1)]
    seen = {start}
    frontier = [start]
    while frontier:
        state = frontier.pop()
        for mask in masks:
            nxt = state ^ mask
            if nxt not in seen:
                seen.add(nxt)
                frontier.append(nxt)
    return len(seen) % (10 ** 9 + 7)
