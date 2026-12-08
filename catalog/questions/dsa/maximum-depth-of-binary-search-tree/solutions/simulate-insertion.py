def max_depth(arr: list[int]) -> int:
    n = len(arr)
    left = [0] * (n + 1)
    right = [0] * (n + 1)
    root = arr[0]
    best = 1
    for x in arr[1:]:
        cur = root
        d = 1
        while True:
            if x < cur:
                if left[cur] == 0:
                    left[cur] = x
                    break
                cur = left[cur]
            else:
                if right[cur] == 0:
                    right[cur] = x
                    break
                cur = right[cur]
            d += 1
        best = max(best, d + 1)
    return best
