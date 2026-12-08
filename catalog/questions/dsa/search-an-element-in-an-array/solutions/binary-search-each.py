def check_presence(arr: list[int], queries: list[int]) -> list[int]:
    out = []
    for x in queries:
        lo, hi = 0, len(arr) - 1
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
