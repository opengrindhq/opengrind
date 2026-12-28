def distinct_char_subsequences(s: str) -> list[str]:
    result = []
    used = set()
    chosen = []

    def go(start):
        for i in range(start, len(s)):
            if s[i] in used:
                continue
            used.add(s[i])
            chosen.append(s[i])
            result.append("".join(chosen))
            go(i + 1)
            # Slip: the letter leaves the string here, but it is never taken out of used.
            chosen.pop()

    go(0)
    return result
