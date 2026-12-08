def count_of_substrings(word, k):
    # Wrong on purpose: the check only asks for four of the vowels, so a u can be missing.
    total = 0
    for start in range(len(word)):
        seen = set()
        consonants = 0
        for end in range(start, len(word)):
            if word[end] in "aeiou":
                seen.add(word[end])
            else:
                consonants += 1
            if consonants > k:
                break
            if consonants == k and {"a", "e", "i", "o"} <= seen:
                total += 1
    return total
