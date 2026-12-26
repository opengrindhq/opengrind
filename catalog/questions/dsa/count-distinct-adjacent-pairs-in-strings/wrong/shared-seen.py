def count_adjacent_pairs(strings: list[str]) -> list[int]:
    # Wrong on purpose: one set for the whole list, never emptied between strings.
    pairs = set()
    out = []
    for s in strings:
        count = 0
        for i in range(len(s) - 1):
            pair = s[i:i + 2]
            if pair not in pairs:
                pairs.add(pair)
                count += 1
        out.append(count)
    return out
