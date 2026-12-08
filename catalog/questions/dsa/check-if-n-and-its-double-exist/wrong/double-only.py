def check_if_exist(arr: list[int]) -> bool:
    seen = set()
    for x in arr:
        if 2 * x in seen:
            return True
        seen.add(x)
    return False
