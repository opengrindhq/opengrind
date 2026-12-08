def build_pattern(n: int) -> list[list[int]]:
    # Wrong on purpose: each row takes its value from its distance to the top or bottom only.
    size = 2 * n - 1
    return [[n - min(i, size - 1 - i) for _ in range(size)] for i in range(size)]
