def sort_vowels(s: str) -> str:
    order = "AEIOUaeiou"  # in code order: uppercase letters come before lowercase ones
    counts = dict.fromkeys(order, 0)
    for ch in s:
        if ch in counts:
            counts[ch] += 1
    # Each vowel, in code order, repeated as many times as it appeared.
    pool = "".join(v * counts[v] for v in order)
    taken = 0
    out = []
    for ch in s:
        put = ch  # a consonant stays where it is
        if ch in counts:
            put = pool[taken]
            taken += 1
        out.append(put)
    return "".join(out)
