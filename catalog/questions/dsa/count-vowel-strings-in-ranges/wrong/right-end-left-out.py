VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    running = [0]
    for word in words:
        counts = word[0] in VOWELS and word[-1] in VOWELS
        running.append(running[-1] + (1 if counts else 0))
    # Mistake: subtracts the count up to r instead of up to r + 1, so the word at r is left out.
    return [running[r] - running[l] for l, r in queries]
