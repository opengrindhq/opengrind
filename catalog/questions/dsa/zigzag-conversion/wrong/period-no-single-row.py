def convert(s: str, num_rows: int) -> str:
    # Wrong on purpose: the step size is 2 * (rows - 1), which is zero when there is one row.
    period = 2 * (num_rows - 1)

    def row_of(i: int) -> int:
        k = i % period
        return k if k < num_rows else period - k

    return "".join("".join(ch for i, ch in enumerate(s) if row_of(i) == r) for r in range(num_rows))
