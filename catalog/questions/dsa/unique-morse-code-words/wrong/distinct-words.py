def unique_morse_representations(words: list[str]) -> int:
    # Wrong on purpose: counts distinct words, never their codes.
    return len(set(words))
