def is_valid(s: str) -> bool:
    # Wrong on purpose: any closing bracket is accepted against any open bracket.
    pile = []
    for c in s:
        if c in ")]}":
            if not pile:
                return False
            pile.pop()
        else:
            pile.append(c)
    return not pile
