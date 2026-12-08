class Entry:
    """One file or folder in the tree, so callers can treat both the same way."""

    def __init__(self, name):
        self.name = name

    def as_directory(self):
        return None

    def as_file(self):
        return None

    def size(self):
        raise NotImplementedError

    def label(self):
        raise NotImplementedError

    def listing(self):
        raise NotImplementedError

    def collect(self, at, wanted, out):
        raise NotImplementedError


class File(Entry):
    """A file: a name and its text."""

    def __init__(self, name, content):
        super().__init__(name)
        self.content = content

    def as_file(self):
        return self

    def size(self):
        return len(self.content)

    def label(self):
        return self.name

    def listing(self):
        return [self.name]

    def collect(self, at, wanted, out):
        pass


class Directory(Entry):
    """A folder: its entries by name, and answers that add up everything inside it."""

    def __init__(self, name):
        super().__init__(name)
        self.children = {}

    def as_directory(self):
        return self

    def child(self, name):
        return self.children.get(name)

    def add(self, entry):
        self.children[entry.name] = entry

    def remove(self, name):
        return self.children.pop(name, None)

    def names(self):
        return sorted(self.children)

    def size(self):
        return sum(child.size() for child in self.children.values())

    def label(self):
        return self.name + "/"

    def listing(self):
        return [self.children[name].label() for name in self.names()]

    def collect(self, at, wanted, out):
        for name in self.names():
            path = ("" if at == "/" else at) + "/" + name
            if name == wanted:
                out.append(path)
            self.children[name].collect(path, wanted, out)
