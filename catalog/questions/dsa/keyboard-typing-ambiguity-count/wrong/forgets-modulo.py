def count_original(s: str) -> int:
    # Wrong on purpose: the modulus 1000000007 is never taken.
    ans = 1
    i = 0
    n = len(s)
    while i < n:
        j = i
        while j < n and s[j] == s[i]:
            j += 1
        size = j - i
        ans = ans * size
        i = j
    return ans
