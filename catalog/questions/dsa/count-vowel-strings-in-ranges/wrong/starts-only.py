VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    # Mistake: checks only the first letter of each word.
    running = [0]
    for word in words:
        running.append(running[-1] + (1 if word[0] in VOWELS else 0))
    return [running[r + 1] - running[l] for l, r in queries]
