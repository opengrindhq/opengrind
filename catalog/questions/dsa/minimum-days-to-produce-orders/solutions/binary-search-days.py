def min_days(times: list[int], orders: int) -> int:
    # The fastest machine alone fills the order by day hi, so the answer is no later.
    lo, hi = 1, min(times) * orders
    while lo < hi:
        mid = (lo + hi) // 2
        made = 0
        for i, t in enumerate(times):
            made += mid // t  # whole items machine i has finished by day mid
            if made >= orders:
                break  # already enough, so the other machines needn't be counted
        if made >= orders:
            hi = mid  # every later day is enough too; mid may still be the first
        else:
            lo = mid + 1  # every earlier day is too early as well
    return lo
