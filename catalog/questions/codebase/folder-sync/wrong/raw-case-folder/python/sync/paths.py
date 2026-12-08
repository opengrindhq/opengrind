"""Paths inside a synced folder, as snapshots write them: relative to the folder's top and split by
'/', such as 'photos/2024/beach.jpg'. A file at the top has no '/' in its path, and its folder is
the top itself, written ''.

The backup disk doesn't tell upper case from lower case, so 'Photos/Beach.JPG' and
'photos/beach.jpg' name the same file there. Code that compares paths compares fold(path); what
the plan prints keeps the spelling the snapshot gave.
"""

ALLOWED = set("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-")


def fold(path):
    """The form two paths are compared in."""
    return path.lower()


def parent(path):
    """The folder a path is in: 'photos/2024/beach.jpg' gives 'photos/2024', 'notes.txt' gives ''."""
    cut = path.rfind("/")
    return path[:cut] if cut >= 0 else ""


def name(path):
    """The last part of a path: 'photos/2024/beach.jpg' gives 'beach.jpg'."""
    return path[path.rfind("/") + 1:]


def problem(path):
    """Why a path can't be synced, or None when it can."""
    if not path:
        return "empty path"
    if path.startswith("/"):
        return "path starts at the root of the disk"
    for part in path.split("/"):
        if part in ("", ".", ".."):
            return f"path has a part {part!r}"
        if not set(part) <= ALLOWED:
            return "path has a character snapshots don't write"
    return None
