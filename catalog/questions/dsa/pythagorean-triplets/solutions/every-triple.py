def has_pythagorean_triplet(nums: list[int]) -> bool:
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                a, b, c = sorted((nums[i], nums[j], nums[k]))
                if a * a + b * b == c * c:
                    return True
    return False
