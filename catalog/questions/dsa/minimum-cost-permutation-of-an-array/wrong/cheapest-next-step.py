def find_permutation(nums):
    # Wrong on purpose: always step to the unused value whose step is cheapest from here.
    n = len(nums)
    perm, used, cur = [0], {0}, 0
    while len(perm) < n:
        k = min((k for k in range(n) if k not in used), key=lambda k: abs(cur - nums[k]))
        perm.append(k)
        used.add(k)
        cur = k
    return perm
