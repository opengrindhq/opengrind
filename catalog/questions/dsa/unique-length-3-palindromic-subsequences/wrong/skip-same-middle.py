def count_palindromic_subsequence(s: str) -> int:
    # Wrong on purpose: only accepts middle letters that differ from the end letter.
    first: dict[str, int] = {}
    last: dict[str, int] = {}
    for i, letter in enumerate(s):
        first.setdefault(letter, i)
        last[letter] = i
    total = 0
    for letter, start in first.items():
        end = last[letter]
        if end - start >= 2:
            total += len(set(s[start + 1:end]) - {letter})
    return total
