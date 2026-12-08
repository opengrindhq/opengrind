def kth_smallest_prime_fraction(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: only fractions with a numerator of 1 are considered.
    fractions = [(arr[0], arr[j]) for j in range(1, len(arr))]
    fractions.sort(key=lambda f: f[0] / f[1])
    return list(fractions[k - 1])
