def gcd_of_strings(str1: str, str2: str) -> str:
    # Wrong on purpose: returns the longest common prefix, which need not divide either string.
    n = 0
    while n < min(len(str1), len(str2)) and str1[n] == str2[n]:
        n += 1
    return str1[:n]
