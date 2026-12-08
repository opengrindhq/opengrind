from collections import Counter


def max_palindromes_after_operations(words: list[str]) -> int:
    # Wrong on purpose: the words are taken in the order given, and the scan stops at the first one that doesn't fit.
    letters = Counter("".join(words))
    pairs = sum(count // 2 for count in letters.values())
    best = 0
    for word in words:
        need = len(word) // 2
        if need > pairs:
            break
        pairs -= need
        best += 1
    return best
