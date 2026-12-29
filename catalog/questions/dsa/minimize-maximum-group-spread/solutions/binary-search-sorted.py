def min_max_spread(photos: list[int], k: int) -> int:
    a = sorted(photos)
    n = len(a)

    def starts(limit: int) -> list[int]:
        # ok[j] is 1 when a group can start at photo j: the photos before it split into groups within the limit.
        ok = [1]
        # prefix[j] counts the 1s before place j.
        prefix = [0, 1]
        lo = 0  # the farthest back a group can start and stay within the limit
        for i in range(1, n + 1):
            # the last photo of the group, and the latest start that leaves k photos in it
            newest, last = a[i - 1], i - k
            good = 0
            while newest - a[lo] > limit:
                lo += 1
            if lo <= last:
                upto, before = prefix[last + 1], prefix[lo]
                good = upto - before
            ok.append(1 if good > 0 else 0)
            prefix.append(prefix[i] + ok[i])
        return ok

    low, high = 0, a[-1] - a[0]
    while low < high:
        mid = (low + high) // 2
        ok = starts(mid)
        if ok[n] == 1:
            high = mid
        else:
            low = mid + 1
    return low
