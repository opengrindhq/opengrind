def count_of_substrings(word, k):
    # Wrong on purpose: each right end adds at most one substring, so extra leading vowels that could be trimmed are never counted.
    counts = {v: 0 for v in "aeiou"}
    missing = 5
    consonants = 0
    left = 0
    total = 0
    for ch in word:
        if ch in counts:
            if counts[ch] == 0:
                missing -= 1
            counts[ch] += 1
        else:
            consonants += 1
        while consonants > k:
            gone = word[left]
            left += 1
            if gone in counts:
                counts[gone] -= 1
                if counts[gone] == 0:
                    missing += 1
            else:
                consonants -= 1
        if missing == 0 and consonants == k:
            total += 1
    return total
