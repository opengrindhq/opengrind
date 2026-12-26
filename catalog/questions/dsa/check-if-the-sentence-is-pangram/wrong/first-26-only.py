def check_if_pangram(sentence: str) -> bool:
    # Wrong on purpose: only the first 26 letters of the sentence are read.
    return len(set(sentence[:26])) == 26
