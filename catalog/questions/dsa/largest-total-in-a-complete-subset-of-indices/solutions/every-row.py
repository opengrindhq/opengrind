def maximum_sum(nums: list[int]) -> int:
    n = len(nums)
    # Every square a product of two positions could be.
    squares = {r * r for r in range(1, n + 1)}
    best = 0
    for i in range(1, n + 1):
        # products[j - 1] is i * j, for every position j.
        products = [i * j for j in range(1, n + 1)]
        total = 0
        for j in range(1, n + 1):
            if products[j - 1] in squares:
                total += nums[j - 1]
        best = max(best, total)
    return best
