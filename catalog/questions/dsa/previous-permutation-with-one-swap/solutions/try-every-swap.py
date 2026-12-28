def prev_perm_opt1(arr: list[int]) -> list[int]:
    n = len(arr)
    best = []  # empty until a smaller list is found
    for i in range(n - 1):
        for j in range(i + 1, n):
            candidate = list(arr)
            candidate[i], candidate[j] = arr[j], arr[i]
            # Only a swap that puts a smaller value first makes the list smaller.
            if arr[i] > arr[j]:
                if not best or candidate > best:
                    best = candidate
    return best if best else list(arr)
