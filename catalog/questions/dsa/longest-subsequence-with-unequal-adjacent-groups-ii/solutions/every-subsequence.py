def get_words_in_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    n = len(words)
    longest: list[int] = []
    # Each bit of mask says whether that word is picked.
    for mask in range(1, 1 << n):
        picked = [i for i in range(n) if (mask >> i) & 1]
        valid = True
        for k in range(1, len(picked)):
            a, b = picked[k - 1], picked[k]
            if groups[a] == groups[b] or not one_letter_apart(words[a], words[b]):
                valid = False
                break
        if valid and len(picked) > len(longest):
            longest = picked
    return [words[i] for i in longest]


def one_letter_apart(a: str, b: str) -> bool:
    if len(a) != len(b):
        return False
    diff = 0
    for k in range(len(a)):
        if a[k] != b[k]:
            diff += 1
            if diff > 1:
                return False
    return diff == 1
