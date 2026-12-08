def min_halving_operations(nums: list[int]) -> int:
    def cost(x, parity):
        k = 0
        while x % 2 != parity:
            x //= 2
            k += 1
        return k
    start_even = sum(cost(x, i % 2) for i, x in enumerate(nums))
    start_odd = sum(cost(x, (i + 1) % 2) for i, x in enumerate(nums))
    return min(start_even, start_odd)
