def min_segment_end_sum(nums: list[int], targets: list[int]) -> int:
    INF = float("inf")
    n = len(nums)
    # before[s]: least total for the first s numbers, split into the pieces handled so far
    before = [INF] * (n + 1)
    before[0] = 0
    for t in targets:
        after = [INF] * (n + 1)
        # for each AND value of nums[start..i], the least `before` over the starts that give it
        least_by_and = {}
        for i, x in enumerate(nums):
            extended = {}
            for value, least in least_by_and.items():
                key = value & x
                if least < extended.get(key, INF):
                    extended[key] = least
            if before[i] < extended.get(x, INF):
                extended[x] = before[i]
            least_by_and = extended
            if t in least_by_and:
                # this piece ends at nums[i], and its value is that last number
                after[i + 1] = least_by_and[t] + x
        before = after
    return before[n] if before[n] < INF else -1
