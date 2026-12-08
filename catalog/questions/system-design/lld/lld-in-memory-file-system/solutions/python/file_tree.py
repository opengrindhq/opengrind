from entries import Directory, File
from paths import Path


class FileTree:
    """Owns the root folder, walks a path to its entry, and checks every refusal before changing anything."""

    def __init__(self):
        self.root = Directory("")

    def resolve(self, path):
        at = self.root
        for part in path.parts:
            folder = at.as_directory()
            if folder is None:
                return None
            at = folder.child(part)
            if at is None:
                return None
        return at

    def folder_at(self, path):
        entry = self.resolve(path)
        return None if entry is None else entry.as_directory()

    def mkdir(self, text):
        path = Path.parse(text)
        if path is None or self.resolve(path) is not None:
            return False
        at = self.root
        for part in path.parts:
            following = at.child(part)
            if following is None:
                following = Directory(part)
                at.add(following)
            at = following.as_directory()
            if at is None:
                return False
        return True

    def write_file(self, text, content):
        path = Path.parse(text)
        if path is None or path.is_root():
            return False
        parent = self.folder_at(path.parent())
        if parent is None:
            return False
        existing = parent.child(path.name())
        if existing is None:
            parent.add(File(path.name(), content))
            return True
        file = existing.as_file()
        if file is None:
            return False
        file.content = content
        return True

    def read_file(self, text):
        path = Path.parse(text)
        entry = None if path is None else self.resolve(path)
        file = None if entry is None else entry.as_file()
        return "" if file is None else file.content

    def list(self, text):
        path = Path.parse(text)
        entry = None if path is None else self.resolve(path)
        return [] if entry is None else entry.listing()

    def remove(self, text):
        path = Path.parse(text)
        if path is None or path.is_root():
            return False
        parent = self.folder_at(path.parent())
        return parent is not None and parent.remove(path.name()) is not None

    def move(self, source_text, target_text):
        source = Path.parse(source_text)
        target = Path.parse(target_text)
        if source is None or target is None or source.is_root() or target.is_root() or target.within(source):
            return False
        origin = self.folder_at(source.parent())
        destination = self.folder_at(target.parent())
        if origin is None or destination is None:
            return False
        entry = origin.child(source.name())
        if entry is None or destination.child(target.name()) is not None:
            return False
        origin.remove(source.name())
        entry.name = target.name()
        destination.add(entry)
        return True

    def size(self, text):
        path = Path.parse(text)
        entry = None if path is None else self.resolve(path)
        return -1 if entry is None else entry.size()

    def find(self, text, name):
        path = Path.parse(text)
        folder = None if path is None else self.folder_at(path)
        if folder is None:
            return []
        out = []
        folder.collect(path.text(), name, out)
        return sorted(out)
