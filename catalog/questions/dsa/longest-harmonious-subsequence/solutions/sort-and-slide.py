def find_l_h_s(nums: list[int]) -> int:
    ordered = sorted(nums)
    best = 0
    left = 0
    for right in range(len(ordered)):
        high = ordered[right]
        while high - ordered[left] > 1:
            left += 1
        low = ordered[left]
        spread = high - low
        length = right - left + 1
        if spread == 1:
            best = max(best, length)
    return best
