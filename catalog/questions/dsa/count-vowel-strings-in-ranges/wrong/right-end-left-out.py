VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    running = [0]
    for word in words:
        counts = word[0] in VOWELS and word[-1] in VOWELS
        running.append(running[-1] + (1 if counts else 0))
    answers = []
    for q, (l, r) in enumerate(queries):
        # Mistake: reads running[r], not running[r + 1], so the word at r is left out.
        up_to_r = running[r]
        before_l = running[l]
        answers.append(up_to_r - before_l)
    return answers
