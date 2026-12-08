def unique_morse_representations(words: list[str]) -> int:
    # Wrong on purpose: groups words that have the same letters, ignoring their order.
    return len({"".join(sorted(word)) for word in words})
