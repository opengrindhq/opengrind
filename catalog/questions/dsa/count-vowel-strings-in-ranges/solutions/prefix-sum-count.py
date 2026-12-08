VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    # running[i] counts the qualifying words among the first i words.
    running = [0]
    for word in words:
        counts = word[0] in VOWELS and word[-1] in VOWELS
        running.append(running[-1] + (1 if counts else 0))
    return [running[r + 1] - running[l] for l, r in queries]
