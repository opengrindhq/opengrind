def find_replace_string(s: str, indices: list[int], sources: list[str], targets: list[str]) -> str:
    # Start index -> (length of the source, target), only for edits whose source really is there.
    edits = {}
    for i, src, tgt in zip(indices, sources, targets):
        if s.startswith(src, i):
            edits[i] = (len(src), tgt)
    out = []
    pos = 0
    for i in sorted(edits):
        length, tgt = edits[i]
        out.append(s[pos:i])
        out.append(tgt)
        pos = i + length
    out.append(s[pos:])
    return "".join(out)
