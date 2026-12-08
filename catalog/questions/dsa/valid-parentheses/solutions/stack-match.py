def is_valid(s: str) -> bool:
    closer_to_opener = {")": "(", "]": "[", "}": "{"}
    pile: list[str] = []
    for c in s:
        if c in closer_to_opener:
            if not pile or pile[-1] != closer_to_opener[c]:
                return False
            pile.pop()
        else:
            pile.append(c)
    return not pile
