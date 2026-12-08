def convert(s: str, num_rows: int) -> str:
    if num_rows == 1:
        return s
    period = 2 * (num_rows - 1)

    def row_of(i: int) -> int:
        k = i % period
        return k if k < num_rows else period - k

    return "".join("".join(ch for i, ch in enumerate(s) if row_of(i) == r) for r in range(num_rows))
