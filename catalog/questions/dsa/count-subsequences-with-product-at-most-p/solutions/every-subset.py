# Tries every subsequence. Correct on small inputs, but one more value doubles the work, so 1000 values never finish.


def count_product_subsequences(nums: list[int], p: int) -> int:
    n = len(nums)
    count = 0
    for mask in range(1, 1 << n):
        # Each bit of mask says whether that position is taken. Starting at 1 leaves out the empty choice.
        chosen = []
        product = 1
        for i in range(n):
            if (mask >> i) & 1:
                chosen.append(i)
                product *= nums[i]
        if product <= p:
            count += 1
    return count % (10**9 + 7)
