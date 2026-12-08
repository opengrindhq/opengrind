def min_max_spread(photos: list[int], k: int) -> int:
    a = sorted(photos)
    n = len(a)

    def feasible(limit: int) -> bool:
        # ok[i]: the first i photos can be split into groups of at least k, each with error at most limit.
        ok = [0] * (n + 1)
        ok[0] = 1
        # prefix[x]: how many of ok[0..x-1] are set.
        prefix = [0] * (n + 2)
        prefix[1] = 1
        lo = 0  # smallest start whose group ending at photo i-1 stays within limit
        for i in range(1, n + 1):
            if i >= k:
                while a[i - 1] - a[lo] > limit:
                    lo += 1
                # the last group starts at some j in [lo, i - k] with ok[j] set
                if lo <= i - k and prefix[i - k + 1] - prefix[lo] > 0:
                    ok[i] = 1
            prefix[i + 1] = prefix[i] + ok[i]
        return ok[n] == 1

    low, high = 0, a[-1] - a[0]
    while low < high:
        mid = (low + high) // 2
        if feasible(mid):
            high = mid
        else:
            low = mid + 1
    return low
