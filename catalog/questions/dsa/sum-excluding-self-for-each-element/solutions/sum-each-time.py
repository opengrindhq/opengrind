def sum_excluding_self(arr: list[int]) -> list[int]:
    out = []
    for i in range(len(arr)):
        others = 0
        for j in range(len(arr)):
            if j != i:
                others += arr[j]
        out.append(others)
    return out
