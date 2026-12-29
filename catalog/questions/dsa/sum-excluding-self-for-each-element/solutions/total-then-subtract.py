def sum_excluding_self(arr: list[int]) -> list[int]:
    total = 0
    for i in range(len(arr)):
        total += arr[i]
    out = []
    for i in range(len(arr)):
        others = total - arr[i]
        out.append(others)
    return out
