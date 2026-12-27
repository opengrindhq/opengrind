from dataclasses import dataclass, field


@dataclass
class Folder:
    name: str
    kids: dict = field(default_factory=dict)  # subfolder name -> Folder


def delete_duplicate_folder(paths: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: folders match when their subfolder names match, without checking what sits inside them.
    top = Folder("/")
    for path in paths:
        folder = top
        for name in path:
            folder = folder.kids.setdefault(name, Folder(name))
    counts = {}

    def tally(folder):
        for child in folder.kids.values():
            if child.kids:
                key = " ".join(sorted(child.kids))
                copies = counts[key] = counts.get(key, 0) + 1
                tally(child)

    tally(top)
    kept = []

    def collect(folder, prefix):
        for child in folder.kids.values():
            if child.kids and counts[" ".join(sorted(child.kids))] > 1:
                continue
            path = prefix + [child.name]
            kept.append(path)
            collect(child, path)

    collect(top, [])
    return kept
