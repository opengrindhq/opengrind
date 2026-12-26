def are_almost_equal(s1: str, s2: str) -> bool:
    diff = []
    for i in range(len(s1)):
        if s1[i] != s2[i]:
            if len(diff) == 2:
                return False
            diff.append(i)
    if not diff:
        return True
    if len(diff) == 1:
        return False
    first, second = diff
    return s1[first] == s2[second] and s1[second] == s2[first]
