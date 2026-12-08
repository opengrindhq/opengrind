def find_kth_positive(arr: list[int], k: int) -> int:
    # Wrong on purpose: counts only the gaps between neighbouring entries, so the missing numbers below the first entry are never counted.
    missing = 0
    for i in range(1, len(arr)):
        gap = arr[i] - arr[i - 1] - 1
        if missing + gap >= k:
            return arr[i - 1] + (k - missing)
        missing += gap
    return arr[-1] + (k - missing)
