def letter_frequencies(s: str) -> list[int]:
    return [s.count(chr(ord("a") + i)) for i in range(26)]
