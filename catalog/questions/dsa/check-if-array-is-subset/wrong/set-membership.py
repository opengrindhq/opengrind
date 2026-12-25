def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    # Wrong on purpose: ignores how many copies each value needs.
    seen = set(arr1)
    for value in arr2:
        if value not in seen:
            return False
    return True
