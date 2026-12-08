def sparse_search(words: list[str], target: str) -> int:
    # Wrong on purpose: the middle entry is compared as-is, even when it is an empty string.
    lo, hi = 0, len(words) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if words[mid] == target:
            return mid
        if words[mid] < target:
            lo = mid + 1
        else:
            hi = mid - 1
    return -1
