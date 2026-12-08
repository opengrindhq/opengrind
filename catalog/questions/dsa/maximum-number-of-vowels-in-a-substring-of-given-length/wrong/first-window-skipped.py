def max_vowels(s, k):
    # Wrong on purpose: the first window is counted, but its count is never compared with the best.
    vowels = set("aeiou")
    count = sum(c in vowels for c in s[:k])
    best = 0
    for i in range(k, len(s)):
        count += s[i] in vowels
        count -= s[i - k] in vowels
        best = max(best, count)
    return best
