def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    # Wrong on purpose: refuses any word letter already used, even when the pattern letter was seen before.
    def matches(word: str) -> bool:
        forward, used = {}, set()
        for p, c in zip(pattern, word):
            if p not in forward:
                forward[p] = c
            elif forward[p] != c:
                return False
            if c in used:
                return False
            used.add(c)
        return True

    return [w for w in words if matches(w)]
