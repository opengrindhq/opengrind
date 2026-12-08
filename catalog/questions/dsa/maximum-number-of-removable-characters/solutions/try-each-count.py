def maximum_removals(s: str, p: str, removable: list[int]) -> int:
    for k in range(len(removable), -1, -1):
        gone = set(removable[:k])
        j = 0
        for idx, ch in enumerate(s):
            if j < len(p) and idx not in gone and ch == p[j]:
                j += 1
        if j == len(p):
            return k
    return 0
