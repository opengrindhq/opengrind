def maximum_removals(s: str, p: str, removable: list[int]) -> int:
    # Wrong on purpose: the search stops one short, so removing every listed index is never tried.
    def still_subsequence(k: int) -> bool:
        gone = set(removable[:k])
        j = 0
        for idx, ch in enumerate(s):
            if j < len(p) and idx not in gone and ch == p[j]:
                j += 1
        return j == len(p)

    low, high = 0, len(removable) - 1
    while low < high:
        mid = (low + high + 1) // 2
        if still_subsequence(mid):
            low = mid
        else:
            high = mid - 1
    return low
