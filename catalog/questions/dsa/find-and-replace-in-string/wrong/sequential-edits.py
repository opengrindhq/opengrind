def find_replace_string(s: str, indices: list[int], sources: list[str], targets: list[str]) -> str:
    # Wrong on purpose: each edit looks at the string as the earlier edits left it.
    t = s
    for start, source, target in zip(indices, sources, targets):
        end = start + len(source)
        found = t[start:end]
        if found == source:
            t = t[:start] + target + t[end:]
    return t
