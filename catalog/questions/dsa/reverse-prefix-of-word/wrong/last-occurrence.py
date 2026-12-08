def reverse_prefix(word: str, ch: str) -> str:
    # Wrong on purpose: stops at the last occurrence of ch instead of the first.
    end = word.rfind(ch)
    if end == -1:
        return word
    return word[:end + 1][::-1] + word[end + 1:]
