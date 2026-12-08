def count_original(s: str) -> int:
    # Wrong on purpose: the product is never reduced modulo 1000000007.
    ans = 1
    i = 0
    n = len(s)
    while i < n:
        j = i
        while j < n and s[j] == s[i]:
            j += 1
        ans *= j - i
        i = j
    return ans
