def concatenated_divisibility(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    full = (1 << n) - 1
    # pw[i] is 10 to the power of nums[i]'s digit count, taken mod k.
    pw = [pow(10, len(str(x)), k) for x in nums]
    # good[mask][rem] is True when the numbers outside mask can follow a prefix with remainder rem and end at 0.
    good = [[False] * k for _ in range(full + 1)]
    good[full][0] = True
    for mask in range(full - 1, -1, -1):
        for rem in range(k):
            for j in range(n):
                if not mask >> j & 1 and good[mask | 1 << j][(rem * pw[j] + nums[j]) % k]:
                    good[mask][rem] = True
                    break
    if not good[0][0]:
        return []
    order = sorted(range(n), key=lambda i: nums[i])
    out = []
    mask, rem = 0, 0
    while mask != full:
        for j in order:
            if mask >> j & 1:
                continue
            nr = (rem * pw[j] + nums[j]) % k
            if good[mask | 1 << j][nr]:
                out.append(nums[j])
                mask |= 1 << j
                rem = nr
                break
    return out
