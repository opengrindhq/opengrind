def missing_number(arr: list[int]) -> int:
    n = len(arr)
    first = arr[0]
    step = (arr[-1] - first) // n  # n values seen plus one missing: n steps from first to last
    for i in range(n):
        value = arr[i]
        expected = first + i * step
        if value != expected:
            return expected
    return arr[-1]  # never reached: the last value always comes after the gap
