def kth_smallest_prime_fraction(arr: list[int], k: int) -> list[int]:
    n = len(arr)

    def count_at_most(x):
        # Counts the fractions at most x, and returns the largest of them as a pair.
        count = 0
        best = None
        j = 1
        for i in range(n - 1):
            j = max(j, i + 1)
            # A larger denominator makes the fraction smaller, so move j right until it is at most x.
            while j < n and arr[i] > x * arr[j]:
                j += 1
            count += n - j
            if j < n and (best is None or arr[i] * best[1] > best[0] * arr[j]):
                best = (arr[i], arr[j])
        return count, best

    lo, hi = 0.0, 1.0
    for _ in range(100):
        mid = (lo + hi) / 2
        if count_at_most(mid)[0] >= k:
            hi = mid
        else:
            lo = mid
    return list(count_at_most(hi)[1])
