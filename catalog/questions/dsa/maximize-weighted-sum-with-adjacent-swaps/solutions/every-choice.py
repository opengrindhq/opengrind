def max_weighted_sum(arr: list[int]) -> int:
    def best_from(i: int) -> int:
        # The largest gain from swaps among the values from index i on.
        if i >= len(arr) - 1:
            return 0  # one value or none: no pair to swap
        rest = best_from(i + 2)  # swapping i and i + 1 uses both
        change = arr[i] - arr[i + 1]
        swap = rest + change
        leave = best_from(i + 1)
        best = max(leave, swap)
        return best

    total = 0
    for i, v in enumerate(arr):
        total += v * (i + 1)
    return total + best_from(0)
