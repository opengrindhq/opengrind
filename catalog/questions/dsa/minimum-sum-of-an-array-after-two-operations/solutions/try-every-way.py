def min_array_sum(nums: list[int], k: int, op1: int, op2: int) -> int:
    # options[i]: what value i can become, as (halvings used, subtractions used, the value left).
    options = []
    for x in nums:
        half = (x + 1) // 2
        results = [(0, 0, x), (1, 0, half)]
        both = []
        if x >= k:
            lower = x - k
            results.append((0, 1, lower))
            both.append((lower + 1) // 2)
        if half >= k:
            both.append(half - k)
        if both:
            results.append((1, 1, min(both)))
        options.append(results)

    best = float("inf")
    after = nums[:]

    def choose(i, a, b):
        # Values before i are decided, with a halvings and b subtractions used on them.
        nonlocal best
        if i == len(nums):
            total = sum(after)
            best = min(best, total)
            return
        for halvings, subtractions, value in options[i]:
            if a + halvings <= op1 and b + subtractions <= op2:
                after[i] = value
                choose(i + 1, a + halvings, b + subtractions)

    choose(0, 0, 0)
    return best
