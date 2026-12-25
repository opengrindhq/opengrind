# Wrong on purpose: only looks at the values for N from 0 to x minus 1, so the list comes back short.
def first_terms(x: int) -> list[int]:
    return [3 * n + 2 for n in range(x) if (3 * n + 2) % 4 != 0]
