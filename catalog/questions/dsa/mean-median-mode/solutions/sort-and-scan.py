from math import gcd


def mean_median_mode(nums: list[int]) -> list[int]:
    n = len(nums)
    total = sum(nums)
    s = sorted(nums)
    g = gcd(total, n)
    if n % 2 == 1:
        med_p, med_q = s[n // 2], 1
    else:
        pair = s[n // 2 - 1] + s[n // 2]
        h = gcd(pair, 2)
        med_p, med_q = pair // h, 2 // h
    best_mode, best_count = s[0], 0
    i = 0
    while i < n:
        j = i
        while j < n and s[j] == s[i]:
            j += 1
        count = j - i
        if count > best_count:
            best_count = count
            best_mode = s[i]
        i = j
    return [total // g, n // g, med_p, med_q, best_mode]
