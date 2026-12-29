def min_segment_end_sum(nums: list[int], targets: list[int]) -> int:
    INF = float("inf")
    n = len(nums)
    # before[i]: least total for the first i numbers, cut into the pieces handled so far
    before = [INF] * (n + 1)
    before[0] = 0
    for t in targets:
        after = [INF] * (n + 1)
        # for each AND value of nums[start..end], the least `before` over the starts that give it
        least_by_and = {}
        for end, x in enumerate(nums):
            # every stored group takes in x, and a new piece may start at x
            offers = [(value & x, least) for value, least in least_by_and.items()]
            if before[end] < INF:
                offers.append((x, before[end]))
            least_by_and = {}
            for value, least in offers:
                if least < least_by_and.get(value, INF):
                    least_by_and[value] = least
            if t in least_by_and:
                # this piece ends at nums[end], and its value is that last number
                cheapest = least_by_and[t]
                total = cheapest + x
                after[end + 1] = total
        before = after
    return before[n] if before[n] < INF else -1
