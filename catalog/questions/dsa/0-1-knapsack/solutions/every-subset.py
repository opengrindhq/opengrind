def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # Try every subset of items, and keep the most value among the subsets that fit.
    n = len(values)
    best = 0
    for mask in range(1 << n):
        # Bit i of mask says whether item i is taken.
        taken = []
        total_weight = 0
        total_value = 0
        for i in range(n):
            if mask >> i & 1:
                taken.append(values[i])
                total_weight += weights[i]
                total_value += values[i]
        if total_weight <= capacity and total_value > best:
            best = total_value
    return best
