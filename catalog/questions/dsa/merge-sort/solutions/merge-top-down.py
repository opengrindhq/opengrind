def merge_sort(nums: list[int]) -> list[int]:
    if len(nums) <= 1:
        return nums[:]
    mid = len(nums) // 2
    left = merge_sort(nums[:mid])
    right = merge_sort(nums[mid:])
    merged = []
    i = j = 0
    while i < len(left) and j < len(right):
        front_left = left[i]
        front_right = right[j]
        # On ties the left value goes first.
        if front_left <= front_right:
            merged.append(front_left)
            i += 1
        else:
            merged.append(front_right)
            j += 1
    merged.extend(left[i:])
    merged.extend(right[j:])
    return merged
