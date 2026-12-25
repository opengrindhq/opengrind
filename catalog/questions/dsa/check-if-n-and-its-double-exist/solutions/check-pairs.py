def check_if_exist(arr: list[int]) -> bool:
    n = len(arr)
    for i in range(n):
        for j in range(n):
            twice = 2 * arr[j]
            if i != j and arr[i] == twice:
                return True
    return False
