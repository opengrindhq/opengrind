def longest_beautiful_substring(word):
    best = 0
    for start in range(len(word)):
        found = set()
        for end in range(start, len(word)):
            if end > start and word[end] < word[end - 1]:
                break  # the letters went backwards, so no longer piece from this start is in order
            found.add(word[end])
            if len(found) == 5:
                best = max(best, end - start + 1)
    return best
