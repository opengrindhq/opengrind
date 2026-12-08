def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    # Wrong on purpose: ignores how many copies each value needs.
    seen = set(arr1)
    return all(x in seen for x in arr2)
