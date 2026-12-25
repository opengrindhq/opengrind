def longest_after_one_change(arr: list[int]) -> int:
    # Wrong on purpose: a window may hold one place where the values fail to rise, and nothing else is checked.
    best = 0
    start = 0
    bad = 0
    for end in range(len(arr)):
        if end > 0 and arr[end] <= arr[end - 1]:
            bad += 1
        while bad > 1:
            if arr[start + 1] <= arr[start]:
                bad -= 1
            start += 1
        best = max(best, end - start + 1)
    return best
