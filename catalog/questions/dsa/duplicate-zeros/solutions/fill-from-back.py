def duplicate_zeros(arr: list[int]) -> None:
    n = len(arr)
    zeros = arr.count(0)
    # The final layout has n + zeros slots. Fill it from the back, reading the original values.
    src, dst = n - 1, n - 1 + zeros
    while src >= 0:
        if dst < n:
            arr[dst] = arr[src]
        dst -= 1
        if arr[src] == 0:
            if dst < n:
                arr[dst] = 0
            dst -= 1
        src -= 1
