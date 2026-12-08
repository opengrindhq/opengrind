def is_circular_sentence(sentence: str) -> bool:
    # Wrong on purpose: ignore letter case before comparing.
    s = sentence.lower()
    if s[0] != s[-1]:
        return False
    for i, ch in enumerate(s):
        if ch == " " and s[i - 1] != s[i + 1]:
            return False
    return True
