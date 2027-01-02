MOD = 10**9 + 7


def magical_product_sum(m: int, k: int, nums: list[int]) -> int:
    n = len(nums)
    fact = [1] * (m + 1)
    for i in range(1, m + 1):
        fact[i] = fact[i - 1] * i
    counts = [0] * n  # how many picks each position gets
    carried = [0] * n
    written = [0] * n
    result = 0

    def weigh():
        nonlocal result
        orders = fact[m]
        product = 1
        ones = 0
        carry = 0
        for position in range(n):
            c = counts[position]
            orders //= fact[c]
            product = product * pow(nums[position], c, MOD) % MOD
            carried[position] = carry
            total = carry + c
            written[position] = total & 1
            ones += total & 1
            carry = total >> 1
        ones += bin(carry).count("1")  # the carry past the last position is part of the sum too
        worth = orders * product % MOD if ones == k else 0
        result = (result + worth) % MOD

    def split(position, left):
        if position == n - 1:  # the last position takes every pick that is left
            counts[position] = left
            weigh()
            return
        for c in range(left, -1, -1):
            counts[position] = c
            split(position + 1, left - c)

    split(0, m)
    return result
