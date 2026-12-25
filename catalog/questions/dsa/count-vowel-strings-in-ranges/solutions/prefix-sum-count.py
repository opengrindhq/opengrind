VOWELS = "aeiou"


def vowel_strings(words: list[str], queries: list[list[int]]) -> list[int]:
    # running[i] is how many of the words before index i count.
    running = [0]
    for word in words:
        first = word[0]
        last = word[-1]
        adds = 1 if first in VOWELS and last in VOWELS else 0
        running.append(running[-1] + adds)
    answers = []
    for l, r in queries:
        up_to_r = running[r + 1]
        before_l = running[l]
        answers.append(up_to_r - before_l)
    return answers
