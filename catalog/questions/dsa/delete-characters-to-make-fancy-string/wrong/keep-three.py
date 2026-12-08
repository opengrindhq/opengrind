def make_fancy_string(s):
    # Wrong on purpose: lets a third equal letter in, so runs of three survive.
    out = []
    for ch in s:
        if len(out) >= 3 and out[-1] == ch and out[-2] == ch and out[-3] == ch:
            continue
        out.append(ch)
    return "".join(out)
