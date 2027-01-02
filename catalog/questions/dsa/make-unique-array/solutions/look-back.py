def min_removals(arr: list[int]) -> int:
    removals = 0
    for i in range(len(arr)):
        extra = False
        for j in range(i):
            if arr[j] == arr[i]:  # an earlier copy already stays
                extra = True
                break
        if extra:
            removals += 1
    return removals
