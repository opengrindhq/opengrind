def max_turbulence_size(arr: list[int]) -> int:
    # Wrong on purpose: an equal pair leaves the running lengths unchanged instead of ending the run.
    best = up = down = 1
    for i in range(1, len(arr)):
        if arr[i - 1] < arr[i]:
            up, down = down + 1, 1
        elif arr[i - 1] > arr[i]:
            up, down = 1, up + 1
        best = max(best, up, down)
    return best
