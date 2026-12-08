def min_cost_traversal(a: list[int], b: list[int], a_to_b: int, b_to_a: int) -> int:
    # best_a is the cheapest total so far that ends on a; best_b the same for b.
    best_a, best_b = a[0], b[0]
    for i in range(1, len(a)):
        new_a = min(best_a, best_b + b_to_a) + a[i]
        new_b = min(best_b, best_a + a_to_b) + b[i]
        best_a, best_b = new_a, new_b
    return min(best_a, best_b)
