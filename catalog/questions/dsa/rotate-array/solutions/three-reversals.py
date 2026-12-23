def rotate(nums: list[int], k: int) -> None:
    n = len(nums)
    k %= n  # full turns change nothing

    def reverse_range(start: int, end: int) -> None:
        i, j = start, end
        while i < j:
            nums[i], nums[j] = nums[j], nums[i]
            i += 1
            j -= 1

    reverse_range(0, n - 1)  # the last k values come to the front, backwards
    reverse_range(0, k - 1)
    reverse_range(k, n - 1)
