def can_reach(arr: list[int], start: int) -> bool:
    # Wrong on purpose: only ever jumps to the right.
    n = len(arr)
    seen = [False] * n
    i = start
    while True:
        if arr[i] == 0:
            return True
        if seen[i]:
            return False
        seen[i] = True
        i = i + arr[i]
        if i >= n:
            return False
