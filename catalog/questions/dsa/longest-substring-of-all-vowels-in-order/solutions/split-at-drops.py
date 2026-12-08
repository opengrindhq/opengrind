def longest_beautiful_substring(word):
    best = 0
    start = 0
    for end in range(1, len(word) + 1):
        if end == len(word) or word[end] < word[end - 1]:
            # word[start:end] never goes backwards, so it is beautiful when it holds all five vowels.
            if len(set(word[start:end])) == 5:
                best = max(best, end - start)
            start = end
    return best
