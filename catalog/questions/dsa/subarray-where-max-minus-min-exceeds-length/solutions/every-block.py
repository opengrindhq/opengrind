def find_subarray(arr: list[int]) -> list[int]:
    n = len(arr)
    for l in range(n):
        mx = mn = arr[l]
        for r in range(l, n):
            mx = max(mx, arr[r])
            mn = min(mn, arr[r])
            gap = mx - mn
            length = r - l + 1
            if gap > length:
                return [l + 1, r + 1]
    return [-1, -1]
