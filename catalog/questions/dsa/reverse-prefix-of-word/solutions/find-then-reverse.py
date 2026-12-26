def reverse_prefix(word: str, ch: str) -> str:
    # The part to reverse ends at the first ch. -1 means none was found.
    end = -1
    for i in range(len(word)):
        letter = word[i]
        if letter == ch:
            end = i
            break
    if end == -1:
        return word

    letters = list(word)
    left, right = 0, end
    while left < right:
        first, last = letters[left], letters[right]
        letters[left], letters[right] = last, first
        left += 1
        right -= 1
    return "".join(letters)
