def min_length(s: str) -> int:
    # Wrong on purpose: one left-to-right pass that skips a pair and never looks back at kept letters.
    kept = 0
    i = 0
    while i < len(s):
        if s[i:i + 2] in ("AB", "CD"):
            i += 2
        else:
            kept += 1
            i += 1
    return kept
