def num_special_equiv_groups(words: list[str]) -> int:
    keys = set()
    for word in words:
        even = "".join(sorted(word[0::2]))
        odd = "".join(sorted(word[1::2]))
        keys.add((even, odd))
    return len(keys)
