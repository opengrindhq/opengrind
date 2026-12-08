def number_of_subarrays(nums: list[int], k: int) -> int:
    # Wrong on purpose: the empty starting position is never counted, so pieces starting at the first value are missed.
    seen = {}
    odd = 0
    count = 0
    for x in nums:
        odd += x % 2
        if odd >= k:
            count += seen.get(odd - k, 0)
        seen[odd] = seen.get(odd, 0) + 1
    return count
