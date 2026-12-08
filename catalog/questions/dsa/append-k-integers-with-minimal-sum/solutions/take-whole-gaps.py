def minimal_k_sum(nums: list[int], k: int) -> int:
    total = 0
    last = 0  # the last value passed over so far
    need = k
    for x in sorted(set(nums)):
        if need == 0:
            break
        # Free numbers between last and x: last + 1 up to x - 1.
        take = min(x - last - 1, need)
        if take > 0:
            total += (2 * last + take + 1) * take // 2
            need -= take
        last = x
    # Whatever is still needed comes right after the largest value.
    total += (2 * last + need + 1) * need // 2
    return total
