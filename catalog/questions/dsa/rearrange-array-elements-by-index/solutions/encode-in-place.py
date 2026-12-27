def rearrange_by_index(arr: list[int]) -> None:
    n = len(arr)
    # Each slot becomes its old value plus n times its new value.
    for i in range(n):
        named = arr[i]
        # The remainder by n is the old value, even in a slot that has already changed.
        new_value = arr[named] % n
        arr[i] = both = named + n * new_value
    # Dividing by n drops the old value and leaves the new one.
    for i in range(n):
        arr[i] //= n
