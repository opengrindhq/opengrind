def prev_perm_opt1(arr: list[int]) -> list[int]:
    best = None
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            # Only a swap that puts a smaller value first makes the list smaller.
            if arr[i] > arr[j]:
                candidate = list(arr)
                candidate[i], candidate[j] = candidate[j], candidate[i]
                if best is None or candidate > best:
                    best = candidate
    return best if best is not None else list(arr)
