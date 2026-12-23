def fib(n: int) -> int:
    if n < 2:
        return n  # positions 0 and 1 hold 0 and 1
    newer = fib(n - 1)
    older = fib(n - 2)
    total = older + newer
    return total
