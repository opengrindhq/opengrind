def max_num_of_substrings(s: str) -> list[str]:
    # Wrong on purpose: each letter's first-to-last span is used as it stands, without widening it to cover the letters inside.
    first, last = {}, {}
    for i, ch in enumerate(s):
        first.setdefault(ch, i)
        last[ch] = i
    spans = sorted((last[ch], first[ch]) for ch in first)
    chosen, last_end = [], -1
    for right, left in spans:
        if left > last_end:
            chosen.append(s[left:right + 1])
            last_end = right
    return chosen
