def has_triplet(arr: list[int]) -> bool:
    n = len(arr)
    for i in range(n):
        for j in range(n):
            total = arr[i] + arr[j]
            for k in range(n):
                if len({i, j, k}) == 3 and arr[k] == total:
                    return True
    return False
