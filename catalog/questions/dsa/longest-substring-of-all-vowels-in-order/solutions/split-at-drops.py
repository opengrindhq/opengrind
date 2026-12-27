def longest_beautiful_substring(word):
    n = len(word)
    best = 0
    start = 0
    for end in range(1, n + 1):
        before = word[end - 1]
        if end == n or word[end] < before:
            # word[start:end] never goes backwards, so it is beautiful when it holds all five vowels.
            length = end - start
            vowels = len(set(word[start:end]))
            if vowels == 5:
                best = max(best, length)
            start = end
    return best
