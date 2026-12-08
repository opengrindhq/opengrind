def reverse_prefix(word: str, ch: str) -> str:
    # Wrong on purpose: reverses up to the letter but leaves the letter itself out of the reversal.
    i = word.find(ch)
    if i == -1:
        return word
    return word[:i][::-1] + word[i:]
