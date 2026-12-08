def find_replace_string(s: str, indices: list[int], sources: list[str], targets: list[str]) -> str:
    # Wrong on purpose: every edit is applied at its index without checking that its source is there.
    edits = {}
    for i, src, tgt in zip(indices, sources, targets):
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
