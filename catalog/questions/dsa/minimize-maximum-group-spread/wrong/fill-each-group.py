def min_max_spread(photos: list[int], k: int) -> int:
    # Wrong on purpose: the check keeps every group open for as long as the limit allows, and never closes one early.
    a = sorted(photos)
    low, high = 0, a[-1] - a[0]
    while low < high:
        mid = (low + high) // 2
        groups = [[a[0]]]
        for photo in a[1:]:
            if photo - groups[-1][0] <= mid:
                groups[-1].append(photo)
            else:
                groups.append([photo])
        sizes = [len(group) for group in groups]
        fewest = min(sizes)
        if fewest >= k:
            high = mid
        else:
            low = mid + 1
    return low
