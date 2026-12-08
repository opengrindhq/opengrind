def alternating_doubling_jumps(arr: list[int], start: int, x: int) -> list[int]:
    # Wrong on purpose: the doubling target is taken after adding x to the current index.
    a = list(arr)
    n = len(a)
    p = start
    go_left = True
    while True:
        target = 2 * (a[p] + x)
        found = -1
        if go_left:
            for k in range(p - 1, -1, -1):
                if a[k] == target:
                    found = k
                    break
        else:
            for k in range(p + 1, n):
                if a[k] == target:
                    found = k
                    break
        if found < 0:
            return a
        a[p] += x
        p = found
        go_left = not go_left
