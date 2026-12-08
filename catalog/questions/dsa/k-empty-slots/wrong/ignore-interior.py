def k_empty_slots(bulbs: list[int], k: int) -> int:
    # Wrong on purpose: checks only the bulbs k + 1 steps away and forgets the bulbs between them.
    n = len(bulbs)
    on = [False] * (n + 2)
    for day, p in enumerate(bulbs, 1):
        on[p] = True
        if p - k - 1 >= 1 and on[p - k - 1]:
            return day
        if p + k + 1 <= n and on[p + k + 1]:
            return day
    return -1
