def sort_sentence(s: str) -> str:
    # Wrong on purpose: the tokens are sorted as text, so the letters decide the order before the digits do.
    words = sorted(s.split(" "))
    return " ".join(word[:-1] for word in words)
