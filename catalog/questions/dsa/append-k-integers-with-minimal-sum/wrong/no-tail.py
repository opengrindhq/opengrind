def minimal_k_sum(nums: list[int], k: int) -> int:
    # Takes free numbers from the gaps between values, and forgets the numbers past the largest value.
    total = 0
    last = 0
    need = k
    for x in sorted(set(nums)):
        take = min(x - last - 1, need)
        if take > 0:
            total += (2 * last + take + 1) * take // 2
            need -= take
        last = x
    return total
