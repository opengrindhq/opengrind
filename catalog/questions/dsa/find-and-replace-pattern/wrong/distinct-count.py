def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    # Wrong on purpose: compares only how many different letters each side uses.
    want = len(set(pattern))
    return [w for w in words if len(set(w)) == want]
