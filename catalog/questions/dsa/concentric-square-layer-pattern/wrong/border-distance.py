# Wrong on purpose: counts from the outside edge inward.
def magical_pattern(n: int) -> list[list[int]]:
    size = 2 * n - 1
    return [[min(i, j, size - 1 - i, size - 1 - j) + 1 for j in range(size)] for i in range(size)]
