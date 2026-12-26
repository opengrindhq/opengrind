def count_valid_words(sentence: str) -> int:
    # Wrong on purpose: allows one punctuation mark anywhere in the token, not only at the end.
    tokens = sentence.split()
    count = 0
    for token in tokens:
        if any(ch.isdigit() for ch in token):
            continue
        if token.count("-") > 1:
            continue
        if sum(token.count(m) for m in "!.,") > 1:
            continue
        i = token.find("-")
        if i != -1 and not (0 < i < len(token) - 1 and token[i - 1].isalpha() and token[i + 1].isalpha()):
            continue
        count += 1
    return count
