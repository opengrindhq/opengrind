def num_special_equiv_groups(words: list[str]) -> int:
    # Wrong on purpose: groups anagrams together, forgetting that letters cannot cross between even and odd positions.
    return len({"".join(sorted(w)) for w in words})
