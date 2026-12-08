def is_isogram(text: str) -> bool:
    # Wrong on purpose: letters are compared as written, so a capital and a lowercase letter differ.
    seen = set()
    for ch in text:
        if not ch.isalpha():
            continue
        if ch in seen:
            return False
        seen.add(ch)
    return True
