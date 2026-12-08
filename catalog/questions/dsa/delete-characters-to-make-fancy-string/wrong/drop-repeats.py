def make_fancy_string(s):
    # Wrong on purpose: drops any letter that repeats the one before it.
    out = []
    for ch in s:
        if out and out[-1] == ch:
            continue
        out.append(ch)
    return "".join(out)
