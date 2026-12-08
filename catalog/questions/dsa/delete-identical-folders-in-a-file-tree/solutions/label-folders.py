def delete_duplicate_folder(paths: list[list[str]]) -> list[list[str]]:
    # A folder is {"kids": {name: folder}, "label": int}. Empty folders keep label 0.
    top = {"kids": {}, "label": 0}
    for path in paths:
        node = top
        for name in path:
            node = node["kids"].setdefault(name, {"kids": {}, "label": 0})
    labels = {}  # sorted (name, child label) pairs -> label
    counts = {}  # label -> how many non-empty folders have it

    def label_of(folder):
        if not folder["kids"]:
            return 0
        key = tuple(sorted((name, label_of(child)) for name, child in folder["kids"].items()))
        label = labels.setdefault(key, len(labels) + 1)
        folder["label"] = label
        counts[label] = counts.get(label, 0) + 1
        return label

    for child in top["kids"].values():
        label_of(child)

    kept = []

    def collect(folder, prefix):
        for name, child in folder["kids"].items():
            if child["kids"] and counts[child["label"]] > 1:
                continue
            path = prefix + [name]
            kept.append(path)
            collect(child, path)

    collect(top, [])
    return kept
