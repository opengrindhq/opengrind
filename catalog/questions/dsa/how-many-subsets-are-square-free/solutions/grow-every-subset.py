PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
MOD = 1_000_000_007


def repeated_prime(product: int) -> int:
    # A prime that is in the product twice, or 0 when there is none.
    for p in PRIMES:
        if product % (p * p) == 0:
            return p
    return 0


def extend(nums: list[int], start: int, product: int) -> int:
    # Counts this subset and every square-free one made by adding later positions to it.
    total = 1
    for i in range(start, len(nums)):
        value = nums[i]
        grown = product * value
        repeated = repeated_prime(grown)
        square_free = repeated == 0
        if square_free:
            total += extend(nums, i + 1, grown)
    return total % MOD


def square_free_subsets(nums: list[int]) -> int:
    return (extend(nums, 0, 1) - 1) % MOD
