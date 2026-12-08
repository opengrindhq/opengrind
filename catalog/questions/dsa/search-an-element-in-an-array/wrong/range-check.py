def check_presence(arr: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: answer 1 whenever the query lies between the smallest and largest values.
    low, high = arr[0], arr[-1]
    return [1 if low <= x <= high else 0 for x in queries]
