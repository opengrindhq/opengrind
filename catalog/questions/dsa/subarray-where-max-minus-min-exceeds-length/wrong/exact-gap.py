def find_subarray(arr: list[int]) -> list[int]:
    # Wrong on purpose: accepts a block whose gap equals its length, but the task needs strictly greater.
    n = len(arr)
    for l in range(n):
        mx = mn = arr[l]
        for r in range(l, n):
            mx = max(mx, arr[r])
            mn = min(mn, arr[r])
            if mx - mn >= r - l + 1:
                return [l + 1, r + 1]
    return [-1, -1]
