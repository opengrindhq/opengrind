def count_valid_words(sentence: str) -> int:
    # Wrong on purpose: a token with no letter at all is rejected, even a lone punctuation mark.
    tokens = sentence.split()
    count = 0
    for token in tokens:
        if not any(ch.isalpha() for ch in token):
            continue
        if any(ch.isdigit() for ch in token):
            continue
        hyphens = token.count("-")
        marks = sum(token.count(m) for m in "!.,")
        if hyphens <= 1 and marks <= 1:
            count += 1
    return count
