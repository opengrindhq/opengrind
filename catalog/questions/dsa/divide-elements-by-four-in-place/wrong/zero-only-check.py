def divide_by_four_in_place(arr: list[int]) -> None:
    # Wrong on purpose: only the original 0 gets -1; values 1 to 3 also divide to 0 and are missed.
    for i, value in enumerate(arr):
        if value == 0:
            arr[i] = -1
        else:
            arr[i] = value // 4
