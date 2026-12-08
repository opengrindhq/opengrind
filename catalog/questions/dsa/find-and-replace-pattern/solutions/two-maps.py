def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    def matches(word: str) -> bool:
        forward, backward = {}, {}
        for p, c in zip(pattern, word):
            if forward.setdefault(p, c) != c:
                return False
            if backward.setdefault(c, p) != p:
                return False
        return True

    return [w for w in words if matches(w)]
