def divide_by_four_in_place(arr: list[int]) -> None:
    result = []
    for i in range(len(arr)):
        value = arr[i]
        quotient = value // 4
        result.append(quotient if quotient > 0 else -1)
    arr[:] = result  # copy into arr itself; "arr = result" would leave the caller's array unchanged
