def max_heads(arr: list[int]) -> int:
    heads = sum(arr)
    best = 0
    n = len(arr)
    for left in range(n):
        gain = 0
        for right in range(left, n):
            gain += 1 if arr[right] == 0 else -1
            best = max(best, gain)
    return heads + best
