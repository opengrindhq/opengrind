def max_turbulence_size(arr: list[int]) -> int:
    # Wrong on purpose: an equal pair leaves the running lengths unchanged instead of ending the run.
    best = up = down = 1
    for i in range(1, len(arr)):
        before, now = arr[i - 1], arr[i]
        if before < now:
            up, down = down + 1, 1
        elif before > now:
            up, down = 1, up + 1
        best = max(best, up, down)
    return best
