def max_vowels(s, k):
    # Wrong on purpose: the loop stops one letter early, so the window at the very end is never measured.
    vowels = set("aeiou")
    count = sum(c in vowels for c in s[:k])
    best = count
    for i in range(k, len(s) - 1):
        count += s[i] in vowels
        count -= s[i - k] in vowels
        best = max(best, count)
    return best
