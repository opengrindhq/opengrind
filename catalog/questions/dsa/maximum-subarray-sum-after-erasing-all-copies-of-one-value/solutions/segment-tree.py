NEG = float("-inf")


def build(size, total, pre, suf, best):
    for node in range(size - 1, 0, -1):
        l = node << 1
        r = l | 1
        tl, tr = total[l], total[r]
        total[node] = tl + tr
        one_pre, both_pre = pre[l], tl + pre[r]
        pre[node] = one_pre if one_pre > both_pre else both_pre
        one_suf, both_suf = suf[r], tr + suf[l]
        suf[node] = one_suf if one_suf > both_suf else both_suf
        x, y, crossing = best[l], best[r], suf[l] + pre[r]
        inside = x if x > y else y
        best[node] = inside if inside > crossing else crossing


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
    build(size, total, pre, suf, best)

    answer = best[1]
    positions = {}
    for i, v in enumerate(nums):
        positions.setdefault(v, []).append(i)
    for where in positions.values():
        # Phase 0 deletes every copy of the value and reads the root; phase 1 puts the copies back.
        for phase in (0, 1):
            for i in where:
                node = size + i
                if phase == 0:
                    total[node] = 0
                    pre[node] = suf[node] = best[node] = NEG
                else:
                    total[node] = pre[node] = suf[node] = best[node] = nums[i]
                while node > 1:
                    node >>= 1
                    l = node << 1
                    r = l | 1
                    tl, tr = total[l], total[r]
                    total[node] = tl + tr
                    one_pre, both_pre = pre[l], tl + pre[r]
                    pre[node] = one_pre if one_pre > both_pre else both_pre
                    one_suf, both_suf = suf[r], tr + suf[l]
                    suf[node] = one_suf if one_suf > both_suf else both_suf
                    x, y, crossing = best[l], best[r], suf[l] + pre[r]
                    inside = x if x > y else y
                    best[node] = inside if inside > crossing else crossing
            if phase == 0:
                answer = max(answer, best[1])
    return answer
