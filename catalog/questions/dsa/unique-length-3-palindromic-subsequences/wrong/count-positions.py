def count_palindromic_subsequence(s: str) -> int:
    # Wrong on purpose: adds up the middle positions, so a repeated middle letter counts once per copy.
    first: dict[str, int] = {}
    last: dict[str, int] = {}
    for i, letter in enumerate(s):
        first.setdefault(letter, i)
        last[letter] = i
    total = 0
    for letter in first:
        total += max(0, last[letter] - first[letter] - 1)
    return total
