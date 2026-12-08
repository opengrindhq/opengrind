from collections import Counter


def max_palindromes_after_operations(words: list[str]) -> int:
    letters = Counter("".join(words))
    # Swaps can move any letter anywhere, so only the total number of pairs matters.
    pairs = sum(count // 2 for count in letters.values())
    best = 0
    for length in sorted(len(word) for word in words):
        need = length // 2
        if need > pairs:
            break
        pairs -= need
        best += 1
    return best
