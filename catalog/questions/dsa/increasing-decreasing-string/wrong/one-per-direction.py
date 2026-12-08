def sort_string(s):
    # Wrong on purpose: takes one smallest and one largest character at a time, never walking the letters.
    rest = sorted(s)
    out = []
    while rest:
        out.append(rest.pop(0))
        if rest:
            out.append(rest.pop())
    return "".join(out)
