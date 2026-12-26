VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    answers = []
    for l, r in queries:
        total = 0
        for i in range(l, r + 1):
            first = words[i][0]
            last = words[i][-1]
            counts = first in VOWELS and last in VOWELS
            if counts:
                total += 1
        answers.append(total)
    return answers
