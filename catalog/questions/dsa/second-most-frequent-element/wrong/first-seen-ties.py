def second_most_frequent(nums: list[int]) -> int:
    # Wrong on purpose: sort by count only, so tied values keep their first-seen order.
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    order = sorted(counts, key=lambda x: -counts[x])
    return order[1]
