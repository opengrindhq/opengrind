# Tries every subset. Correct on small inputs, but 2 to the power of n subsets is hopeless at 1000 values.


def count_product_subsequences(nums: list[int], p: int) -> int:
    n = len(nums)
    count = 0
    for mask in range(1, 1 << n):
        product = 1
        for i in range(n):
            if (mask >> i) & 1:
                product *= nums[i]
        if product <= p:
            count += 1
    return count % (10**9 + 7)
