def duplicate_zeros(arr: list[int]) -> None:
    # Wrong on purpose: only the first zero is handled, then it stops.
    n = len(arr)
    for i in range(n):
        if arr[i] == 0:
            for j in range(n - 1, i, -1):
                arr[j] = arr[j - 1]
            if i + 1 < n:
                arr[i + 1] = 0
            return
