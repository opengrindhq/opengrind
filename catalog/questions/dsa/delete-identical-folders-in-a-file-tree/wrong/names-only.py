def delete_duplicate_folder(paths: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: folders match when their subfolder names match, without checking what sits inside them.
    top = {}
    for path in paths:
        node = top
        for name in path:
            node = node.setdefault(name, {})
    counts = {}

    def tally(folder):
        for child in folder.values():
            if child:
                key = tuple(sorted(child))
                counts[key] = counts.get(key, 0) + 1
            tally(child)

    tally(top)
    kept = []

    def collect(folder, prefix):
        for name, child in folder.items():
            if child and counts[tuple(sorted(child))] > 1:
                continue
            path = prefix + [name]
            kept.append(path)
            collect(child, path)

    collect(top, [])
    return kept
