def reverse_words(s):
    # Wrong on purpose: only runs of letters are reversed; every other character stays in place.
    out = []
    run = []
    for ch in s:
        if ch.isalpha():
            run.append(ch)
        else:
            out.append("".join(reversed(run)))
            run = []
            out.append(ch)
    out.append("".join(reversed(run)))
    return "".join(out)
