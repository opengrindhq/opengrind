def count_vowel_substrings(word: str) -> int:
    total = 0
    n = len(word)
    for start in range(n):
        seen = set()
        found = 0
        end = start
        while end < n and word[end] in "aeiou":
            seen.add(word[end])
            if len(seen) == 5:
                found += 1
            end += 1
        total += found
    return total
