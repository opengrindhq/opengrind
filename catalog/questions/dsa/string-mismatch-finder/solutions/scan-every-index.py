def mismatches(s1: str, s2: str) -> list[int]:
    diffs = [i for i in range(len(s1)) if s1[i] != s2[i]]
    return diffs if diffs else [-1]
