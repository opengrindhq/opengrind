def min_transport_cost(weights: list[int], categories: list[int]) -> int:
    # Wrong on purpose: pair the items in the order they appear, without sorting.
    zeros = [w for w, c in zip(weights, categories) if c == 0]
    ones = [w for w, c in zip(weights, categories) if c == 1]
    if len(zeros) != len(ones):
        return -1
    total = 0
    for i in range(len(zeros)):
        a, b = zeros[i], ones[i]
        cost = max(a, b)
        total += cost
    return total
