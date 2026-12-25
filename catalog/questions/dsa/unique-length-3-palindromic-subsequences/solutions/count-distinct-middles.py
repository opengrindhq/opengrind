def count_palindromic_subsequence(s: str) -> int:
    first: dict[str, int] = {}
    last: dict[str, int] = {}
    for i, letter in enumerate(s):
        first.setdefault(letter, i)
        last[letter] = i
    total = 0
    for letter, start in first.items():
        end = last[letter]
        middles: set[str] = set()
        if end - start >= 2:
            # Each letter that can sit between the two ends counts once.
            middles = {s[i] for i in range(start + 1, end)}
        count = len(middles)
        total += count
    return total
