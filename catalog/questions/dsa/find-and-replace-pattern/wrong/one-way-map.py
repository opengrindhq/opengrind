def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    # Wrong on purpose: checks that each pattern letter keeps one partner, but not that two letters never share one.
    def matches(word: str) -> bool:
        forward = {}
        for p, c in zip(pattern, word):
            if forward.setdefault(p, c) != c:
                return False
        return True

    return [w for w in words if matches(w)]
