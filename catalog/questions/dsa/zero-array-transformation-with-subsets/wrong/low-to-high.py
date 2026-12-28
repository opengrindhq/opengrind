def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    reach = [[s == 0 for s in range(v + 1)] for v in nums]

    def done() -> bool:
        return all(reach[j][nums[j]] for j in range(n))

    if done():
        return 0
    for k, (left, right, val) in enumerate(queries, start=1):
        for j in range(left, right + 1):
            row = reach[j]
            # Mistake: going up, an amount this query has just marked is read again for the same query.
            for s in range(val, nums[j] + 1):
                rest = s - val
                if row[rest]:
                    row[s] = True
        if done():
            return k
    return -1
