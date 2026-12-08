def rearrange_min_ascii(s: str) -> str:
    # Wrong on purpose: always jump to the closest remaining character.
    rest = list(s)
    out = [rest.pop(0)]
    while rest:
        last = ord(out[-1])
        j = min(range(len(rest)), key=lambda k: abs(ord(rest[k]) - last))
        out.append(rest.pop(j))
    return ''.join(out)
