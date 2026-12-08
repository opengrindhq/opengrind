def split_array_with_equal_sums(nums: list[int]) -> bool:
    n = len(nums)
    prefix = [0] * (n + 1)
    for index, value in enumerate(nums):
        prefix[index + 1] = prefix[index] + value
    total = prefix[n]
    for mid in range(3, n - 3):
        left_sums = set()
        for left in range(1, mid - 1):
            if prefix[left] == prefix[mid] - prefix[left + 1]:
                left_sums.add(prefix[left])
        if not left_sums:
            continue
        for right in range(mid + 2, n - 1):
            third = prefix[right] - prefix[mid + 1]
            fourth = total - prefix[right + 1]
            if third == fourth and third in left_sums:
                return True
    return False
