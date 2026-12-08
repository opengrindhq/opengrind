def add_bold_tag(s: str, words: list[str]) -> str:
    spans = []
    for word in words:
        for start in range(len(s) - len(word) + 1):
            if s.startswith(word, start):
                spans.append((start, start + len(word)))
    spans.sort()
    merged: list[tuple[int, int]] = []
    for start, end in spans:
        # Wrong on purpose: spans that only touch are kept apart, so they get two pairs of tags.
        if merged and start < merged[-1][1]:
            merged[-1] = (merged[-1][0], max(merged[-1][1], end))
        else:
            merged.append((start, end))
    pieces: list[str] = []
    pos = 0
    for start, end in merged:
        pieces.append(s[pos:start])
        pieces.append("<b>" + s[start:end] + "</b>")
        pos = end
    pieces.append(s[pos:])
    return "".join(pieces)
