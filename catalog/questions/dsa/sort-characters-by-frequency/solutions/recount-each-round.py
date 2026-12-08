def frequency_sort(s: str) -> str:
    out = []
    left = s
    while left:
        # Recount what is left, then write every copy of the most frequent character.
        counts = {}
        for ch in left:
            counts[ch] = counts.get(ch, 0) + 1
        best = max(counts, key=lambda c: counts[c])
        out.append(best * counts[best])
        left = "".join(ch for ch in left if ch != best)
    return "".join(out)
