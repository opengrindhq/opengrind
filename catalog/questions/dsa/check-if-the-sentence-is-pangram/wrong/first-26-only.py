def check_if_pangram(sentence: str) -> bool:
    # Wrong on purpose: only the first 26 characters are looked at.
    return len(set(sentence[:26])) == 26
