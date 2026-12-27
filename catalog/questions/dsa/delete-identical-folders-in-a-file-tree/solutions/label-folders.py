from dataclasses import dataclass, field


@dataclass
class Folder:
    name: str
    kids: dict = field(default_factory=dict)  # subfolder name -> Folder
    label: int | None = None


def delete_duplicate_folder(paths: list[list[str]]) -> list[list[str]]:
    top = Folder("/")
    for path in paths:
        folder = top
        for name in path:
            folder = folder.kids.setdefault(name, Folder(name))

    labels = {}  # what a folder holds, as text -> its label
    counts = {}  # label -> how many folders have it; empty folders are not counted

    def label_of(folder):
        if not folder.kids:
            folder.label = 0
            return 0
        key = " ".join(f"{name}:{label_of(folder.kids[name])}" for name in sorted(folder.kids))
        label = folder.label = labels.setdefault(key, len(labels) + 1)
        counts[label] = counts.get(label, 0) + 1
        return label

    for child in top.kids.values():
        label_of(child)

    kept = []

    def collect(folder, prefix):
        for child in folder.kids.values():
            copies = counts.get(child.label, 0)
            if copies > 1:
                continue
            path = prefix + [child.name]
            kept.append(path)
            collect(child, path)

    collect(top, [])
    return kept
