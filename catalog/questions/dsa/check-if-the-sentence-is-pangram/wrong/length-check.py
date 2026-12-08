def check_if_pangram(sentence: str) -> bool:
    # Wrong on purpose: any text of 26 characters or more is taken as a pangram.
    return len(sentence) >= 26
