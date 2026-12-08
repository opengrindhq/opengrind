def count_of_substrings(word, k):
    # Wrong on purpose: no upper limit on consonants, so substrings with more than k are counted.
    total = 0
    for start in range(len(word)):
        seen = set()
        consonants = 0
        for end in range(start, len(word)):
            if word[end] in "aeiou":
                seen.add(word[end])
            else:
                consonants += 1
            if consonants >= k and len(seen) == 5:
                total += 1
    return total
