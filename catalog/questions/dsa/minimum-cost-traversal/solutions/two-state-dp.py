def min_cost_traversal(a: list[int], b: list[int], a_to_b: int, b_to_a: int) -> int:
    # best_a is the cheapest total so far that ends on a; best_b the same for b.
    best_a, best_b = a[0], b[0]
    for i in range(1, len(a)):
        # Work out all four ways in from the old totals, then replace them.
        stay_a, switch_to_a = best_a, best_b + b_to_a
        stay_b, switch_to_b = best_b, best_a + a_to_b
        best_a = min(stay_a, switch_to_a) + a[i]
        best_b = min(stay_b, switch_to_b) + b[i]
    return min(best_a, best_b)
