def max_turbulence_size(arr: list[int]) -> int:
    best = 1
    up = down = 1  # longest run ending here whose last step rose / fell; 1 is the element alone
    for i in range(1, len(arr)):
        before, now = arr[i - 1], arr[i]
        if before < now:
            up, down = down + 1, 1
        elif before > now:
            up, down = 1, up + 1
        else:
            up = down = 1
        best = max(best, up, down)
    return best
