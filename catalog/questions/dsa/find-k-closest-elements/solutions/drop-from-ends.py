def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    left, right = 0, len(arr) - 1
    while right - left + 1 > k:
        # The farther end value goes. On a tie the larger one, at the right end, goes.
        if abs(arr[left] - x) > abs(arr[right] - x):
            left += 1
        else:
            right -= 1
    return arr[left:right + 1]
