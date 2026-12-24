def kth_smallest_prime_fraction(arr: list[int], k: int) -> list[int]:
    n = len(arr)
    fractions = []
    for i in range(n):
        top = arr[i]
        later = arr[i + 1:]  # every value that can go under it
        for bottom in later:
            fractions.append((top, bottom))
    ordered = sorted(fractions, key=lambda f: f[0] / f[1])
    position = k - 1  # places are counted from 1, positions from 0
    return list(ordered[position])
