VOWELS = "AEIOUaeiou"  # in code order: uppercase letters come before lowercase ones


def sort_vowels(s: str) -> str:
    counts = dict.fromkeys(VOWELS, 0)
    for ch in s:
        if ch in counts:
            counts[ch] += 1
    # Each vowel, in code order, repeated as many times as it appeared.
    pool = iter("".join(v * counts[v] for v in VOWELS))
    return "".join(next(pool) if ch in counts else ch for ch in s)
