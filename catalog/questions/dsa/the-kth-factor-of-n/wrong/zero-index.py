def kth_factor(n: int, k: int) -> int:
    # Wrong on purpose: reads the list with a 0-based index, so every answer is one place too far along.
    factors = [d for d in range(1, n + 1) if n % d == 0]
    return factors[k] if k < len(factors) else -1
