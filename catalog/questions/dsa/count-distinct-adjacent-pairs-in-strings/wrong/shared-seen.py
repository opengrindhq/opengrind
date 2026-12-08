def count_adjacent_pairs(strings: list[str]) -> list[int]:
    # Wrong on purpose: one collection for the whole batch, never emptied between strings.
    seen = set()
    out = []
    for s in strings:
        new = 0
        for i in range(len(s) - 1):
            pair = s[i:i + 2]
            if pair not in seen:
                seen.add(pair)
                new += 1
        out.append(new)
    return out
