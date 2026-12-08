def shortest_even_odd_product(nums: list[int], k: int) -> int:
    best = -1
    evens = 0
    odds = 0
    right = 0
    n = len(nums)
    for left in range(n):
        while right < n and evens * odds < k:
            if nums[right] % 2 == 0:
                evens += 1
            else:
                odds += 1
            right += 1
        if evens * odds < k:
            break
        if best == -1 or right - left < best:
            best = right - left
        if nums[left] % 2 == 0:
            evens -= 1
        else:
            odds -= 1
    return best
