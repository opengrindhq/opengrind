def max_subset_sum(arr: list[int], k: int) -> int:
    half = len(arr) // 2
    left = subset_sums(arr[:half], k)
    right = subset_sums(arr[half:], k)
    best = 0
    j = len(right) - 1
    for a in left:
        # Too big with a is too big with every later left sum, so j never moves back up.
        while j >= 0 and a + right[j] > k:
            j -= 1
        if j < 0:
            break
        total = a + right[j]
        best = max(best, total)
    return best


def subset_sums(part: list[int], k: int) -> list[int]:
    sums = [0]
    for x in part:
        with_x = [s + x for s in sums]
        sums += [s for s in with_x if s <= k]
    sums.sort()
    return sums
