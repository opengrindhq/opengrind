def find_replace_string(s: str, indices: list[int], sources: list[str], targets: list[str]) -> str:
    # Start position -> (length of the source, target), only for edits whose source really is there in s.
    edits = {}
    for index, source, target in zip(indices, sources, targets):
        matched = s.startswith(source, index)
        if matched:
            edits[index] = (len(source), target)
    ordered = sorted(edits.items())  # by start position
    pieces: list[str] = []
    pos = 0  # everything in s before pos is already dealt with
    for start, (length, new_text) in ordered:
        end = start + length
        untouched = s[pos:start]
        pieces.append(untouched)
        pos = end  # past the source
        pieces.append(new_text)
    untouched = s[pos:]
    pieces.append(untouched)
    return "".join(pieces)
