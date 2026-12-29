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
    lo, hi = min(arr), sum(arr)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        made = count_pieces(mid)
        if made >= need:
            lo = mid
        else:
            hi = mid - 1
    return lo
