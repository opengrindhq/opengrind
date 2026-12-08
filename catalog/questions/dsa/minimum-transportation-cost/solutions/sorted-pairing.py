def min_transport_cost(weights: list[int], categories: list[int]) -> int:
    zeros = sorted(w for w, c in zip(weights, categories) if c == 0)
    ones = sorted(w for w, c in zip(weights, categories) if c == 1)
    if len(zeros) != len(ones):
        return -1
    # The cost of a pair is its larger weight, so neighbours in sorted order are cheapest.
    return sum(max(a, b) for a, b in zip(zeros, ones))
