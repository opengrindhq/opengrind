def num_special_equiv_groups(words: list[str]) -> int:
    # Wrong on purpose: groups anagrams together, forgetting that letters cannot cross between even and odd positions.
    keys = set()
    for word in words:
        key = "".join(sorted(word))
        keys.add(key)
    return len(keys)
