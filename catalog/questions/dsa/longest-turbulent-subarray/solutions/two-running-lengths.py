def max_turbulence_size(arr: list[int]) -> int:
    best = 1
    up = down = 1  # longest valid run ending here whose last step rose / fell
    for i in range(1, len(arr)):
        if arr[i - 1] < arr[i]:
            up, down = down + 1, 1
        elif arr[i - 1] > arr[i]:
            up, down = 1, up + 1
        else:
            up = down = 1
        best = max(best, up, down)
    return best
