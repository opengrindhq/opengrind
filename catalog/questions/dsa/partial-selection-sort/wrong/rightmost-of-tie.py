def partial_selection_sort(nums: list[int], passes: int) -> list[int]:
    # Wrong on purpose: <= moves on to every equal value, so the rightmost of a tie is swapped.
    a = list(nums)
    for k in range(passes):
        smallest = k
        for j in range(k + 1, len(a)):
            if a[j] <= a[smallest]:
                smallest = j
        a[k], a[smallest] = a[smallest], a[k]
    return a
