def longest_beautiful_substring(word):
    # Wrong on purpose: checks that all five vowels appear, but forgets that they must be in order.
    best = 0
    for start in range(len(word)):
        found = set()
        for end in range(start, len(word)):
            found.add(word[end])
            if len(found) == 5 and end - start + 1 > best:
                length = end - start + 1
                best = length
    return best
