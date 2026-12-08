def maximum_removals(s: str, p: str, removable: list[int]) -> int:
    def still_subsequence(k: int) -> bool:
        gone = set(removable[:k])
        j = 0
        for idx, ch in enumerate(s):
            if j < len(p) and idx not in gone and ch == p[j]:
                j += 1
        return j == len(p)

    low, high = 0, len(removable)
    while low < high:
        mid = (low + high + 1) // 2
        if still_subsequence(mid):
            low = mid
        else:
            high = mid - 1
    return low
