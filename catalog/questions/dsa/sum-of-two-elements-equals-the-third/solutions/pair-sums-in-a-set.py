def has_triplet(arr: list[int]) -> bool:
    values = set(arr)
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            total = arr[i] + arr[j]
            if total in values:
                return True
    return False
