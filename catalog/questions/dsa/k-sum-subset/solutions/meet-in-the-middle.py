def max_subset_sum(arr: list[int], k: int) -> int:
    half = len(arr) // 2
    left = subset_sums(arr[:half], k)
    right = subset_sums(arr[half:], k)
    best = 0
    j = len(right) - 1
    for a in left:
        while j >= 0 and a + right[j] > k:
            j -= 1
        if j < 0:
            break
        best = max(best, a + right[j])
    return best


def subset_sums(part: list[int], k: int) -> list[int]:
    sums = [0]
    for x in part:
        sums += [s + x for s in sums if s + x <= k]
    sums.sort()
    return sums
