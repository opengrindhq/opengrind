from collections import Counter


def max_palindromes_after_operations(words: list[str]) -> int:
    # Swaps can move any letter anywhere, so count the letters of all the words together.
    letters = Counter(ch for word in words for ch in word)
    pairs = 0
    for letter, count in letters.items():
        made = count // 2
        pairs += made
    # What a word costs depends only on its length, so the lengths are all we keep.
    lengths = sorted(len(word) for word in words)
    left = pairs
    best = 0
    for length in lengths:
        need = length // 2  # the middle letter of an odd length needs no partner
        if need > left:
            break  # every later word needs at least as many
        left -= need
        best += 1
    return best
