VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    answers = []
    for l, r in queries:
        count = 0
        for i in range(l, r + 1):
            word = words[i]
            if word[0] in VOWELS and word[-1] in VOWELS:
                count += 1
        answers.append(count)
    return answers
