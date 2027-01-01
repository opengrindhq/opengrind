PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
MOD = 1_000_000_007


def repeats_prime(product: int) -> bool:
    return any(product % (p * p) == 0 for p in PRIMES)


def count_good_subsets(nums: list[int]) -> int:
    def choose(i: int, product: int) -> int:
        if repeats_prime(product):
            return 0
        if i == len(nums):
            return 1 if product > 1 else 0
        value = nums[i]
        total = 0
        # Taking the value multiplies the product by it. Skipping it multiplies by 1.
        for factor in (value, 1):
            total += choose(i + 1, product * factor)
        count = total % MOD
        return count

    answer = choose(0, 1)
    return answer
