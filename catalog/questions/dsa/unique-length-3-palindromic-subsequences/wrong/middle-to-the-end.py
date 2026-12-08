def count_palindromic_subsequence(s: str) -> int:
    # Wrong on purpose: the middle letters are read from just after the first copy to the end of the word.
    first: dict[str, int] = {}
    count: dict[str, int] = {}
    for i, letter in enumerate(s):
        first.setdefault(letter, i)
        count[letter] = count.get(letter, 0) + 1
    total = 0
    for letter, start in first.items():
        if count[letter] >= 2:
            total += len(set(s[start + 1:]))
    return total
