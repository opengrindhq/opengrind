def rearrange_by_index(arr: list[int]) -> None:
    # Wrong on purpose: overwrites slots in order, so later slots read values already replaced.
    for i in range(len(arr)):
        arr[i] = arr[arr[i]]
