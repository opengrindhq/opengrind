def rearrange_by_index(arr: list[int]) -> None:
    n = len(arr)
    for i in range(n):
        arr[i] += (arr[arr[i]] % n) * n
    for i in range(n):
        arr[i] //= n
