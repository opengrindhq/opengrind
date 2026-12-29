def count_reachable(s: str, k: int) -> int:
    MOD = 10**9 + 7
    n = len(s)
    windows = n - k + 1
    # Each string is kept as an integer: string position j is bit n - 1 - j.
    start = int(s, 2)
    masks = [((1 << k) - 1) << (n - k - i) for i in range(windows)]
    seen = {start}
    frontier = [start]
    while frontier:
        state = frontier.pop()
        flips = [state ^ mask for mask in masks]
        for nxt in flips:
            if nxt not in seen:
                seen.add(nxt)
                frontier.append(nxt)
    return len(seen) % MOD
