def max_product(nums: list[int], k: int, limit: int) -> int:
    best = -1

    def extend(start: int, sign: int, total: int, product: int) -> None:
        # One subsequence: its alternating sum, its product, and the sign of the number that comes next.
        nonlocal best
        fits = start > 0 and total == k and product <= limit  # start is 0 only when nothing is taken
        if fits:
            best = max(best, product)
        for i in range(start, len(nums)):
            change = sign * nums[i]
            # Any product over the limit is kept as limit + 1. Times 0 it is still 0.
            extend(i + 1, -sign, total + change, min(product * nums[i], limit + 1))

    extend(0, 1, 0, 1)
    return best
