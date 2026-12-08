class FileEntry:
    """One file: its name, full path and size in bytes."""

    def __init__(self, name, path, size):
        self.name = name
        self.path = path
        self.size = size

    def extension(self):
        dot = self.name.rfind(".")
        if dot <= 0 or dot == len(self.name) - 1:
            return ""
        return self.name[dot + 1:].lower()


class Folder:
    """One folder: its files and sub-folders by name, and whether it can be read."""

    def __init__(self, name, path):
        self.name = name
        self.path = path
        self.files = {}
        self.folders = {}
        self.readable = True


def parts(path):
    """The names in a path, or None if the path is not valid. The root has no names."""
    if path == "/":
        return []
    if not path.startswith("/") or path.endswith("/"):
        return None
    names = path[1:].split("/")
    return None if "" in names else names


class FileTree:
    """Owns every folder and file, and walks them."""

    def __init__(self):
        self.root = Folder("", "/")

    def add_dir(self, path):
        names = parts(path)
        parent = self._free_slot(names)
        if parent is None:
            return False
        name = names[-1]
        parent.folders[name] = Folder(name, self._child_path(parent, name))
        return True

    def add_file(self, path, size):
        if size < 0:
            return False
        names = parts(path)
        parent = self._free_slot(names)
        if parent is None:
            return False
        name = names[-1]
        parent.files[name] = FileEntry(name, self._child_path(parent, name), size)
        return True

    def folder_at(self, path):
        names = parts(path)
        if names is None:
            return None
        folder = self.root
        for name in names:
            folder = folder.folders.get(name)
            if folder is None:
                return None
        return folder

    def set_readable(self, path, readable):
        folder = self.folder_at(path)
        if folder is None or folder.readable == readable:
            return False
        folder.readable = readable
        return True

    def walk(self, root, criterion):
        """The paths of the matching files below root, sorted. Unreadable folders are skipped."""
        found = []
        start = self.folder_at(root)
        if start is None:
            return found
        pending = [start]
        while pending:
            folder = pending.pop()
            if not folder.readable:
                continue
            found.extend(f.path for f in folder.files.values() if criterion.matches(f))
            pending.extend(folder.folders.values())
        return sorted(found)

    def unreadable_under(self, root):
        found = []
        start = self.folder_at(root)
        if start is None:
            return found
        pending = [start]
        while pending:
            folder = pending.pop()
            if not folder.readable:
                found.append(folder.path)
                continue
            pending.extend(folder.folders.values())
        return sorted(found)

    def _free_slot(self, names):
        """The parent folder where a new name can go, or None."""
        if not names:
            return None
        parent = self.root
        for name in names[:-1]:
            parent = parent.folders.get(name)
            if parent is None:
                return None
        last = names[-1]
        if last in parent.folders or last in parent.files:
            return None
        return parent

    @staticmethod
    def _child_path(parent, name):
        return "/" + name if parent.path == "/" else parent.path + "/" + name
