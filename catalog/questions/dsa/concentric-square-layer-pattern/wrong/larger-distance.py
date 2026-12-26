# Wrong on purpose: uses the larger distance instead of the smaller one.
def magical_pattern(n: int) -> list[list[int]]:
    size = 2 * n - 1
    mid = n - 1
    return [[max(abs(i - mid), abs(j - mid)) + 1 for j in range(size)] for i in range(size)]
