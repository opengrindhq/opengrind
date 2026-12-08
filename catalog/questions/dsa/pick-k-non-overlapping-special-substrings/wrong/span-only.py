def max_substring_length(s: str, k: int) -> bool:
    # Wrong on purpose: each letter's first-to-last span is taken as the piece, without widening it to the letters inside.
    if k == 0:
        return True
    n = len(s)
    spans = {}
    for i, ch in enumerate(s):
        if ch not in spans:
            spans[ch] = [i, i]
        spans[ch][1] = i
    pieces = sorted((end, start) for start, end in spans.values() if not (start == 0 and end == n - 1))
    count, last_end = 0, -1
    for end, start in pieces:
        if start > last_end:
            count += 1
            last_end = end
    return count >= k
