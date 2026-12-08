MOD = 10**9 + 7


def subsequences_with_middle_mode(nums: list[int]) -> int:
    n = len(nums)
    values = sorted(set(nums))
    index = {v: i for i, v in enumerate(values)}
    a = [index[v] for v in nums]
    d = len(values)
    total = [0] * d
    for v in a:
        total[v] += 1
    # Fix the middle pick at position j. Two picks come from the left (left[] counts those values) and two from the right.
    left = [0] * d
    answer = 0
    for j in range(n):
        x = a[j]
        lx = left[x]
        rx = total[x] - lx - 1
        nl = j - lx
        nr = (n - 1 - j) - rx
        # Over values other than x: the pairs of equal values on each side, and the sums that count pairs of
        # picks with two different values, which the one-copy case needs.
        s2l = 0
        s2r = 0
        a1 = 0
        b1 = 0
        for v in range(d):
            if v == x:
                continue
            lv = left[v]
            rv = total[v] - lv
            pl = lv * (lv - 1) // 2
            pr = rv * (rv - 1) // 2
            s2l += pl
            s2r += pr
            a1 += lv * ((nr - rv) * (nr - rv - 1) // 2 + pr)
            b1 += rv * ((nl - lv) * (nl - lv - 1) // 2 + pl)
        pair_l = lx * (lx - 1) // 2
        pair_r = rx * (rx - 1) // 2
        pick2_l = nl * (nl - 1) // 2
        pick2_r = nr * (nr - 1) // 2
        count = pair_l * pair_r  # all four picks equal x
        count += pair_l * rx * nr + lx * nl * pair_r  # three picks equal x: one other value
        count += pair_l * pick2_r + pick2_l * pair_r + lx * nl * rx * nr  # two picks equal x: any other two values
        # exactly one pick equals x: the other three must all be different values
        count += lx * (a1 - s2r * nl) + rx * (b1 - s2l * nr)
        answer += count
        left[x] += 1
    return answer % MOD
