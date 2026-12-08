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
            chosen.pop()
            used.remove(s[i])

    go(0)
    return result
