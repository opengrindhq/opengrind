def greatest_letter(s: str) -> str:
    best = ""
    for i in range(len(s)):
        upper = s[i].upper()
        other = s[i].swapcase()
        at = s.find(other)
        if at >= 0 and upper > best:
            best = upper
    return best
