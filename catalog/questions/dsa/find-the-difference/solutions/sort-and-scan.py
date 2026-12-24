def find_the_difference(s: str, t: str) -> str:
    sorted_s = sorted(s)
    sorted_t = sorted(t)
    for i in range(len(sorted_s)):
        if sorted_s[i] != sorted_t[i]:
            return sorted_t[i]
    # The sorted copies agree on every position of s, so the added letter sorts last.
    return sorted_t[-1]
