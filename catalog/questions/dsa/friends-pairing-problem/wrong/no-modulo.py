def count_pairings(n: int) -> int:
    # Wrong on purpose: the right recurrence, but the modulo is never applied.
    prev, cur = 1, 1
    for k in range(2, n + 1):
        prev, cur = cur, cur + (k - 1) * prev
    return cur
