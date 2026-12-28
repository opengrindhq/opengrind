def longest_beautiful_substring(word):
    n = len(word)
    best = 0
    for start in range(n):
        found = set()
        for end in range(start, n):
            if end > start and word[end] < word[end - 1]:
                break  # the letters went backwards, so no longer piece from this start is in order
            found.add(word[end])
            length = end - start + 1
            if len(found) == 5:
                best = max(best, length)
    return best
