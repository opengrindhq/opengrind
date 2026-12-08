def reverse_words(s: str) -> str:
    # Wrong on purpose: splitting on single spaces keeps an empty piece for every extra space.
    return " ".join(reversed(s.split(" ")))
