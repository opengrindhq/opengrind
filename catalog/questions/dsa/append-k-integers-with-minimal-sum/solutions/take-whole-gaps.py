def minimal_k_sum(nums: list[int], k: int) -> int:
    values = sorted(set(nums))
    total = 0
    need = k
    last = 0  # the last listed value passed so far
    for x in values:
        if need == 0:
            break
        # The gap before x holds the free numbers last + 1 up to x - 1.
        take = min(x - last - 1, need)
        if take > 0:
            # Lowest plus highest number appended, times how many, halved.
            added = (2 * last + take + 1) * take // 2
            total += added
            need -= take
        last = x
    # Every number after the last value passed is free.
    added = (2 * last + need + 1) * need // 2
    total += added
    answer = total
    return answer
