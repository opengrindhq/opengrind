def kth_factor(n: int, k: int) -> int:
    # Wrong on purpose: only looks at divisors up to the square root, so the partners above it are never counted.
    small = [d for d in range(1, int(n ** 0.5) + 1) if n % d == 0]
    return small[k - 1] if k <= len(small) else -1
