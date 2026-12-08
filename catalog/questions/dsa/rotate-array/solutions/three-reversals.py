def rotate(nums: list[int], k: int) -> None:
    n = len(nums)
    k %= n

    def reverse_range(i: int, j: int) -> None:
        while i < j:
            nums[i], nums[j] = nums[j], nums[i]
            i += 1
            j -= 1

    reverse_range(0, n - 1)
    reverse_range(0, k - 1)
    reverse_range(k, n - 1)
