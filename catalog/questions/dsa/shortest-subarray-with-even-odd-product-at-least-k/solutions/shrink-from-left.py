def shortest_even_odd_product(nums: list[int], k: int) -> int:
    n = len(nums)
    best = -1
    evens = 0
    odds = 0
    right = 0
    score = 0
    for left in range(n):
        while right < n and score < k:
            value = nums[right]
            if value % 2 == 0:
                evens += 1
            else:
                odds += 1
            right += 1
            score = evens * odds
        if score < k:
            break
        length = right - left
        if best == -1 or length < best:
            best = length
        dropped = nums[left]
        if dropped % 2 == 0:
            evens -= 1
        else:
            odds -= 1
        score = evens * odds
    return best
