def partial_selection_sort(nums: list[int], passes: int) -> list[int]:
    a = list(nums)
    for k in range(passes):
        # Walk 1: the smallest value from position k onward.
        least = a[k]
        for j in range(k + 1, len(a)):
            if a[j] < least:
                least = a[j]
        # Walk 2: the first position from k onward that holds it.
        place = k
        while a[place] != least:
            place += 1
        a[k], a[place] = a[place], a[k]
    return a
