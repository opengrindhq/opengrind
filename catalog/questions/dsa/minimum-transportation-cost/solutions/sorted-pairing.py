def min_transport_cost(weights: list[int], categories: list[int]) -> int:
    zeros = sorted(w for w, c in zip(weights, categories) if c == 0)
    ones = sorted(w for w, c in zip(weights, categories) if c == 1)
    if len(zeros) != len(ones):
        return -1
    total = 0
    # The heaviest item left always sets a cost, so give it the heaviest partner left.
    for i in range(len(zeros) - 1, -1, -1):
        a, b = zeros[i], ones[i]
        cost = max(a, b)
        total += cost
    return total
