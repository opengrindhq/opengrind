def add_spaces(s: str, spaces: list[int]) -> str:
    # Wrong on purpose: a position of 0 is dropped, so no space is ever put before the first character.
    kept = [x for x in spaces if x != 0]
    result = []
    p = 0
    for i, ch in enumerate(s):
        if p < len(kept) and kept[p] == i:
            result.append(" ")
            p += 1
        result.append(ch)
    return "".join(result)
