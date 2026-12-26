def tuple_same_product(nums):
    ways = {}  # product -> how many pairs multiply to it
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            product = nums[i] * nums[j]
            ways[product] = ways.get(product, 0) + 1
    total = 0
    for product in ways:
        k = ways[product]
        added = 4 * k * (k - 1)  # k first pairs, k - 1 second pairs, two orders inside each
        total += added
    return total
