def smallest_k(n: int) -> int:
    # N + 1 must be a power of two; then K is half of it.
    if ((n + 1) & n) != 0:
        return -1
    return (n + 1) // 2
