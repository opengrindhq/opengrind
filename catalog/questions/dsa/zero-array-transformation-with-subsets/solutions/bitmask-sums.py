def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    # reach[j] has bit s set when some choice of queries so far lowers position j by exactly s.
    reach = [1] * n
    # Keeps only the bits up to each position's value, which is all that can matter.
    limit = [(1 << (v + 1)) - 1 for v in nums]

    def done() -> bool:
        return all((reach[j] >> nums[j]) & 1 for j in range(n))

    if done():
        return 0
    for k, (left, right, val) in enumerate(queries, start=1):
        for j in range(left, right + 1):
            skip = reach[j]
            take = reach[j] << val
            reach[j] = (skip | take) & limit[j]
        if done():
            return k
    return -1
