def backspace_compare(s: str, t: str) -> bool:
    # Wrong on purpose: calls it a match as soon as either string runs out, and never looks for a letter left in the other.
    def kept_index(text: str, pos: int) -> int:
        skip = 0
        while pos >= 0:
            if text[pos] == "#":
                skip += 1
            elif skip:
                skip -= 1
            else:
                break
            pos -= 1
        return pos

    i, j = len(s) - 1, len(t) - 1
    while True:
        i = kept_index(s, i)
        j = kept_index(t, j)
        if i < 0 or j < 0:
            return True
        if s[i] != t[j]:
            return False
        i -= 1
        j -= 1
