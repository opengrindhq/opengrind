def max_subarrays(n: int, conflicting_pairs: list[list[int]]) -> int:
    best = 0
    for skip in range(len(conflicting_pairs)):
        limit = [0] * (n + 1)
        for idx, (a, b) in enumerate(conflicting_pairs):
            if idx != skip:
                limit[max(a, b)] = max(limit[max(a, b)], min(a, b))
        blocked_up_to = 0
        total = 0
        for r in range(1, n + 1):
            blocked_up_to = max(blocked_up_to, limit[r])
            total += r - blocked_up_to
        best = max(best, total)
    return best
