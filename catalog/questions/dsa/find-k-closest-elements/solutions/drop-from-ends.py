def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    left, right = 0, len(arr) - 1
    while right - left + 1 > k:
        first, last = arr[left], arr[right]
        first_gap = abs(first - x)
        last_gap = abs(last - x)
        # The farther end value goes. On a tie the larger one, at the right end, goes.
        if first_gap > last_gap:
            left += 1
        else:
            right -= 1
    return arr[left:right + 1]
