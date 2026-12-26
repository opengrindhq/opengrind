def split_array_with_equal_sums(nums: list[int]) -> bool:
    # Wrong on purpose: only checks that the first and fourth pieces match, and the second and third.
    n = len(nums)
    prefix = [0] * (n + 1)
    for index, value in enumerate(nums):
        prefix[index + 1] = prefix[index] + value
    total = prefix[n]
    for left in range(1, n):
        for mid in range(left + 2, n):
            for right in range(mid + 2, n - 1):
                first = prefix[left]
                second = prefix[mid] - prefix[left + 1]
                third = prefix[right] - prefix[mid + 1]
                fourth = total - prefix[right + 1]
                if first == fourth and second == third:
                    return True
    return False
