def alternating_doubling_jumps(arr: list[int], start: int, x: int) -> list[int]:
    a = list(arr)
    n = len(a)
    p = start
    go_left = True
    while True:
        value = a[p]
        target = 2 * value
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
        raised = value + x
        a[p] = raised
        p = found
        go_left = not go_left
