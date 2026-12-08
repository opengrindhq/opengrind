def has_triplet(arr: list[int]) -> bool:
    n = len(arr)
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if len({i, j, k}) == 3 and arr[i] + arr[j] == arr[k]:
                    return True
    return False
