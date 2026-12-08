SENTINEL = 10_000


def merge_sort(nums: list[int]) -> list[int]:
    if len(nums) <= 1:
        return nums[:]
    mid = len(nums) // 2
    left = merge_sort(nums[:mid]) + [SENTINEL]
    right = merge_sort(nums[mid:]) + [SENTINEL]
    merged = []
    i = j = 0
    for _ in range(len(nums)):
        if left[i] <= right[j]:
            merged.append(left[i])
            i += 1
        else:
            merged.append(right[j])
            j += 1
    return merged
