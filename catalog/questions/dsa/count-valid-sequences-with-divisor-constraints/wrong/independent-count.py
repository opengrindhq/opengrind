def count_nice_sequences(arr: list[int]) -> int:
    # Wrong on purpose: every unknown position is treated as free with m choices, ignoring the divisor rules.
    result = 1
    for m, x in enumerate(arr, start=1):
        if x == -1:
            result = result * m % (10**9 + 7)
    return result
