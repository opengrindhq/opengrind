def beautiful_substrings(s: str, k: int) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        for end in range(start, n):
            vowels = 0
            consonants = 0
            for i in range(start, end + 1):
                letter = s[i]
                if letter in "aeiou":
                    vowels += 1
                else:
                    consonants += 1
            if vowels == consonants:
                product = vowels * consonants
                if product % k == 0:
                    total += 1
    return total
