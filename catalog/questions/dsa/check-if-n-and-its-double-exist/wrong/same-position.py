def check_if_exist(arr: list[int]) -> bool:
    values = set(arr)
    return any(2 * x in values for x in arr)
