def count_valid_words(sentence: str) -> int:
    # Wrong on purpose: counts at most one hyphen but never checks what sits beside it.
    tokens = sentence.split()
    count = 0
    for token in tokens:
        if any(ch.isdigit() for ch in token):
            continue
        hyphens = token.count("-")
        marks = [i for i, ch in enumerate(token) if ch in "!.,"]
        if hyphens <= 1 and len(marks) <= 1 and (not marks or marks[0] == len(token) - 1):
            count += 1
    return count
