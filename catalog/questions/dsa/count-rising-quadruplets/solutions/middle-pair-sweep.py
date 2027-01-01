def count_rising_quadruplets(nums: list[int]) -> int:
    n = len(nums)
    # above[u]: how many values above u still sit after the current position.
    above = [0] * (n + 1)
    still = [1] * (n + 1)
    still[0] = 0
    still[nums[0]] = 0
    run = 0
    for u in range(n, -1, -1):
        above[u] = run
        run += still[u]
    total = 0
    for k in range(n):
        third = nums[k]
        if k >= 1:
            # Position k is no longer after the third position, so its value leaves the counts.
            for u in range(third):
                above[u] -= 1
        if k < 2:
            continue
        smaller_before = 0
        for j in range(k):
            second = nums[j]
            if second > third:
                bigger_after = above[second]
                groups = smaller_before * bigger_after
                total += groups
            else:
                smaller_before += 1
    return total
