def shortest_even_odd_product(nums: list[int], k: int) -> int:
    best = -1
    for start in range(len(nums)):
        evens = 0
        odds = 0
        for end in range(start, len(nums)):
            if nums[end] % 2 == 0:
                evens += 1
            else:
                odds += 1
            score = evens * odds
            if score >= k:
                length = end - start + 1
                if best == -1 or length < best:
                    best = length
                break
    return best
