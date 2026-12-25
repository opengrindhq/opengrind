def min_speed_on_time(dist: list[int], hour: float) -> int:
    # The hour has at most two decimals, so this is exact.
    hundredths = round(hour * 100)
    last = dist[-1]
    # Every ride but the last uses at least one whole hour. This is the most the last ride can have.
    left = hundredths - 100 * (len(dist) - 1)
    if left <= 0:
        return -1
    # At this speed the rides before the last take one hour each, and the last fits in what is left.
    low, high = 1, max(max(dist), -(-100 * last // left))
    while low < high:
        mid = (low + high) // 2
        # Every ride but the last is rounded up: the next one leaves at a whole hour.
        whole_hours = sum(-(-d // mid) for d in dist[:-1])
        # whole_hours + last / mid <= hour, multiplied through so that nothing is rounded.
        if 100 * (whole_hours * mid + last) <= hundredths * mid:
            high = mid  # every faster speed is on time too; mid may still be the smallest
        else:
            low = mid + 1  # mid is late, so every slower speed is too
    return low
