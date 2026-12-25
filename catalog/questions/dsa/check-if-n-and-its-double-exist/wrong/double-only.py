def check_if_exist(arr: list[int]) -> bool:
    seen = set()
    for i in range(len(arr)):
        x = arr[i]
        twice = 2 * x
        if twice in seen:
            return True
        seen.add(x)
    return False
