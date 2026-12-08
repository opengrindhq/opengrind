def count_vowel_substrings(word: str) -> int:
    # Wrong on purpose: needs all five vowels somewhere in the substring, but lets consonants sit inside it.
    total = 0
    for start in range(len(word)):
        seen = set()
        for end in range(start, len(word)):
            if word[end] in "aeiou":
                seen.add(word[end])
            if len(seen) == 5:
                total += 1
    return total
