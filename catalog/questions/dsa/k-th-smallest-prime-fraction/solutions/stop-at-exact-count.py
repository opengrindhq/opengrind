def kth_smallest_prime_fraction(arr: list[int], k: int) -> list[int]:
    n = len(arr)

    def count_at_most(x):
        # Counts the fractions at most x, and finds the largest of them as a pair.
        count = 0
        best = None
        j = 1  # never moves back: a bigger top needs a bigger bottom
        for i in range(n - 1):
            j = max(j, i + 1)
            # A larger bottom makes the fraction smaller, so move j right until it is at most x.
            while j < n and arr[i] > x * arr[j]:
                j += 1
            count += n - j
            if j < n and (best is None or arr[i] * best[1] > best[0] * arr[j]):
                best = (arr[i], arr[j])
        return count, best

    lo, hi = 0.0, 1.0
    count = 0
    while count != k:
        mid = (lo + hi) / 2
        count, best = count_at_most(mid)
        if count > k:
            hi = mid  # the answer is at most mid
        elif count < k:
            lo = mid  # the answer is above mid
    # Exactly k fractions are at most mid, so the largest of them is number k.
    return list(best)
