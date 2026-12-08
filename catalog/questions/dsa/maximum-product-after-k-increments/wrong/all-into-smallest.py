MOD = 10**9 + 7


def maximum_product(nums: list[int], k: int) -> int:
    # Wrong on purpose: pours every increment into the first smallest number and never looks again.
    nums = sorted(nums)
    nums[0] += k
    product = 1
    for x in nums:
        product = product * x % MOD
    return product
