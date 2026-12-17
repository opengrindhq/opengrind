def is_valid(s: str) -> bool:
    closer_to_opener = {")": "(", "]": "[", "}": "{"}
    pile: list[str] = []
    for c in s:
        if c in closer_to_opener:
            opener = closer_to_opener[c]
            if not pile or pile[-1] != opener:
                return False
            pile.pop()
        else:
            pile.append(c)
    return not pile
