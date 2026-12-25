def are_almost_equal(s1: str, s2: str) -> bool:
    # Wrong on purpose: only handles strings that differ at two positions.
    diff = [i for i in range(len(s1)) if s1[i] != s2[i]]
    if len(diff) != 2:
        return False
    first, second = diff
    return s1[first] == s2[second] and s1[second] == s2[first]
