def count_equal_ends(low: int, high: int) -> int:
    # Wrong on purpose: the range starts after low, so low itself is never checked.
    return sum(1 for x in range(low + 1, high + 1) if str(x)[0] == str(x)[-1])
