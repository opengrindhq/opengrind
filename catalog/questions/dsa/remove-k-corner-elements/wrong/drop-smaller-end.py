def max_remaining_sum(arr: list[int], k: int) -> int:
    left = 0
    right = len(arr) - 1
    kept = sum(arr)
    for _ in range(k):
        front = arr[left]
        back = arr[right]
        # Wrong on purpose: a large end can hide a small element, and this rule never looks behind it.
        if front < back:
            kept -= front
            left += 1
        else:
            kept -= back
            right -= 1
    return kept
