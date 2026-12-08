def max_subarrays(n: int, conflicting_pairs: list[list[int]]) -> int:
    # Wrong on purpose: drop the pair whose smaller number is largest, then count as usual.
    skip = max(range(len(conflicting_pairs)), key=lambda i: min(conflicting_pairs[i]))
    limit = [0] * (n + 1)
    for idx, (a, b) in enumerate(conflicting_pairs):
        if idx != skip:
            limit[max(a, b)] = max(limit[max(a, b)], min(a, b))
    blocked_up_to = 0
    total = 0
    for r in range(1, n + 1):
        blocked_up_to = max(blocked_up_to, limit[r])
        total += r - blocked_up_to
    return total
