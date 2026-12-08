def maximum_prime_difference(nums: list[int]) -> int:
    # Wrong on purpose: the divisor loop never rejects 1, so 1 counts as prime.
    def is_prime(v: int) -> bool:
        return all(v % d for d in range(2, v))

    positions = [i for i, v in enumerate(nums) if is_prime(v)]
    return positions[-1] - positions[0]
