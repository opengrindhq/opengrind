def letter_frequencies(s: str) -> list[int]:
    # Wrong on purpose: marks each letter that appears, but never counts repeats.
    seen = set(s)
    return [1 if chr(97 + i) in seen else 0 for i in range(26)]
