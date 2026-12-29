def num_special_equiv_groups(words: list[str]) -> int:
    keys = set()
    for word in words:
        even = "".join(sorted(word[0::2]))
        odd = "".join(sorted(word[1::2]))
        key = even + "|" + odd
        keys.add(key)
    return len(keys)
