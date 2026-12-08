NEG = -10**18


def max_subarray_sum(nums):
    n = len(nums)
    size = 1
    while size < n:
        size *= 2
    # Node fields over the positions in its range; a deleted position is a neutral leaf (sum 0, no blocks).
    total = [0] * (2 * size)
    pre = [NEG] * (2 * size)
    suf = [NEG] * (2 * size)
    best = [NEG] * (2 * size)
    for i, v in enumerate(nums):
        total[size + i] = pre[size + i] = suf[size + i] = best[size + i] = v
    for j in range(size - 1, 0, -1):
        l = j << 1
        r = l | 1
        tl, tr = total[l], total[r]
        total[j] = tl + tr
        a, b = pre[l], tl + pre[r]
        pre[j] = a if a > b else b
        a, b = suf[r], tr + suf[l]
        suf[j] = a if a > b else b
        x, y, z = best[l], best[r], suf[l] + pre[r]
        m = x if x > y else y
        best[j] = m if m > z else z

    answer = best[1]
    positions = {}
    for i, v in enumerate(nums):
        positions.setdefault(v, []).append(i)
    for where in positions.values():
        # Phase 0 deletes every copy of the value and reads the root; phase 1 puts the copies back.
        for phase in (0, 1):
            for i in where:
                j = size + i
                if phase == 0:
                    total[j] = 0
                    pre[j] = suf[j] = best[j] = NEG
                else:
                    v = nums[i]
                    total[j] = pre[j] = suf[j] = best[j] = v
                j >>= 1
                while j:
                    l = j << 1
                    r = l | 1
                    tl, tr = total[l], total[r]
                    total[j] = tl + tr
                    a, b = pre[l], tl + pre[r]
                    pre[j] = a if a > b else b
                    a, b = suf[r], tr + suf[l]
                    suf[j] = a if a > b else b
                    x, y, z = best[l], best[r], suf[l] + pre[r]
                    m = x if x > y else y
                    best[j] = m if m > z else z
                    j >>= 1
            if phase == 0:
                answer = max(answer, best[1])
    return answer
