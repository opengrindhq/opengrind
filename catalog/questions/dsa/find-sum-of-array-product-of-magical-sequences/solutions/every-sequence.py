MOD = 10**9 + 7


def magical_product_sum(m: int, k: int, nums: list[int]) -> int:
    result = 0

    def extend(picked, power_sum, product):
        nonlocal result
        if picked == m:
            binary = bin(power_sum)[2:]
            ones = binary.count("1")
            if ones == k:
                result = (result + product) % MOD
            return
        for position in range(len(nums)):
            extend(picked + 1, power_sum + (1 << position), product * nums[position] % MOD)

    extend(0, 0, 1)
    return result
