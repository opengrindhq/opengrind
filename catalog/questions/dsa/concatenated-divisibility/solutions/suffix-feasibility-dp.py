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
            # Can one of the numbers left land on a box that can finish?
            good[mask][rem] = any(
                good[mask | 1 << j][(rem * pw[j] + nums[j]) % k] for j in range(n) if not mask >> j & 1
            )
    if not good[0][0]:
        return []
    # Take the smallest number that can still finish, one place at a time.
    order = sorted(range(n), key=lambda i: nums[i])
    out = []
    mask, rem = 0, 0
    while mask != full:
        for j in order:
            if mask >> j & 1:
                continue
            after = mask | 1 << j
            nr = (rem * pw[j] + nums[j]) % k
            if good[after][nr]:
                out.append(nums[j])
                mask = after
                rem = nr
                break
    return out
