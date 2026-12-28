def can_sort_with_gcd_swaps(nums: list[int]) -> bool:
    # Wrong on purpose: asks whether each misplaced value can swap directly with the value that belongs there.
    def gcd(a: int, b: int) -> int:
        while b:
            a, b = b, a % b
        return a

    for original, target in zip(nums, sorted(nums)):
        shared = gcd(original, target)
        if original != target and shared == 1:
            return False
    return True
