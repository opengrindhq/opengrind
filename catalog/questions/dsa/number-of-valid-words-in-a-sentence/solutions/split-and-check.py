def count_valid_words(sentence: str) -> int:
    tokens = sentence.split()
    count = 0
    for token in tokens:
        if is_valid_word(token):
            count += 1
    return count


def is_valid_word(token: str) -> bool:
    hyphens = 0
    marks = 0
    for i, ch in enumerate(token):
        if ch.isdigit():
            return False
        if ch == "-":
            hyphens += 1
            if hyphens > 1 or i == 0 or i == len(token) - 1:
                return False
            if not (token[i - 1].isalpha() and token[i + 1].isalpha()):
                return False
        elif ch in "!.,":
            marks += 1
            if marks > 1 or i != len(token) - 1:
                return False
    return True
