def alternating_doubling_jumps(arr: list[int], start: int, x: int) -> list[int]:
    a = list(arr)
    n = len(a)
    p = start
    go_left = True
    while True:
        value = a[p]
        target = 2 * value
        matches = []
        for k in range(n):
            on_side = k < p if go_left else k > p
            if on_side and a[k] == target:
                matches.append(k)
        if not matches:
            return a
        # Matches are in index order, so the nearest is last on the left and first on the right.
        found = matches[-1] if go_left else matches[0]
        raised = value + x
        a[p] = raised
        p = found
        go_left = not go_left
