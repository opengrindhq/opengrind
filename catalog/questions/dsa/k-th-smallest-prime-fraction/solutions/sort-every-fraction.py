def kth_smallest_prime_fraction(arr: list[int], k: int) -> list[int]:
    fractions = []
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            fractions.append((arr[i], arr[j]))
    fractions.sort(key=lambda f: f[0] / f[1])
    return list(fractions[k - 1])
