def has_pythagorean_triplet(nums: list[int]) -> bool:
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                # The three values in increasing order, so c is the largest.
                a, b, c = sorted((nums[i], nums[j], nums[k]))
                total = a * a + b * b
                target = c * c
                if total == target:
                    return True
    return False
