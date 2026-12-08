def divide_by_four_in_place(arr: list[int]) -> None:
    for i, value in enumerate(arr):
        quotient = value // 4
        arr[i] = quotient if quotient > 0 else -1
