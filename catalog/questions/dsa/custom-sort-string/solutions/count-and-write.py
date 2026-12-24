def custom_sort_string(order: str, s: str) -> str:
    in_order = set(order)
    counts = dict.fromkeys(order, 0)
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    out = []
    for ch in order:
        block = ch * counts[ch]  # empty when s has no copy of ch
        out.append(block)
    # The last block holds every letter that order never mentions.
    block = "".join(ch for ch in s if ch not in in_order)
    out.append(block)
    return "".join(out)
