def divide_chocolates(arr: list[int], k: int) -> int:
    def count_pieces(target: int) -> int:
        pieces = 0
        run = 0
        for x in arr:
            grown = run + x
            if grown >= target:
                pieces += 1
                run = 0
            else:
                run = grown
        return pieces

    need = k + 1
    best = 0
    for target in range(min(arr), sum(arr) + 1):
        made = count_pieces(target)
        if made < need:
            break
        best = target
    return best
