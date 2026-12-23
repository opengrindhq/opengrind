def fib(n: int) -> int:
    older, newer = 0, 1  # the values at positions 0 and 1
    for position in range(n):  # older stands on this position
        total = older + newer
        older = newer
        newer = total
    return older
