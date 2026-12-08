def length_of_last_word(s: str) -> int:
    # Wrong on purpose: splits on single spaces, so trailing spaces leave an empty last piece.
    return len(s.split(" ")[-1])
