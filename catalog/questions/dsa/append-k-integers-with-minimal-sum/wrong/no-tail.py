def minimal_k_sum(nums: list[int], k: int) -> int:
    # Takes free numbers from the gaps before listed values, and forgets the ones after the largest value.
    values = sorted(set(nums))
    total = 0
    need = k
    last = 0
    for x in values:
        take = min(x - last - 1, need)
        if take > 0:
            added = (2 * last + take + 1) * take // 2
            total += added
            need -= take
        last = x
    return total
