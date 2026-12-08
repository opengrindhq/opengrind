def remove_duplicate_letters(s):
    # Wrong on purpose: keeps the first copy of each letter, in the order the letters first appear.
    seen = set()
    out = []
    for ch in s:
        if ch not in seen:
            seen.add(ch)
            out.append(ch)
    return "".join(out)
