def sum_excluding_self(arr: list[int]) -> list[int]:
    out = []
    for i in range(len(arr)):
        s = 0
        for j in range(len(arr)):
            if j != i:
                s += arr[j]
        out.append(s)
    return out
