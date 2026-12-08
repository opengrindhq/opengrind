def check_presence(arr: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: the upper bound stops one element early, so the last value is never compared.
    out = []
    for x in queries:
        lo, hi = 0, len(arr) - 2
        found = 0
        while lo <= hi:
            mid = (lo + hi) // 2
            if arr[mid] == x:
                found = 1
                break
            if arr[mid] < x:
                lo = mid + 1
            else:
                hi = mid - 1
        out.append(found)
    return out
