def count_equal_digit_sum_pairs(nums: list[int]) -> int:
    # Wrong on purpose: counts each unordered pair twice, once for each order.
    seen: dict[int, int] = {}
    pairs = 0
    for x in nums:
        s = sum(int(d) for d in str(x))
        pairs += 2 * seen.get(s, 0)
        seen[s] = seen.get(s, 0) + 1
    return pairs if pairs > 0 else -1
