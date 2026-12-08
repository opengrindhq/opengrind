from criteria import AnyFile, CriteriaBook
from tree import FileTree


class FileSearch:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.tree = FileTree()
        self.book = CriteriaBook()
        self.any_file = AnyFile()

    def add_dir(self, path):
        return self.tree.add_dir(path)

    def add_file(self, path, size):
        return self.tree.add_file(path, size)

    def files_under(self, root):
        return self.tree.walk(root, self.any_file)

    def define_extension(self, name, ext):
        return self.book.define_extension(name, ext)

    def define_name(self, name, text):
        return self.book.define_name(name, text)

    def define_size(self, name, min_bytes, max_bytes):
        return self.book.define_size(name, min_bytes, max_bytes)

    def search(self, root, criterion):
        found = self.book.get(criterion)
        return [] if found is None else self.tree.walk(root, found)

    def define_and(self, name, first, second):
        return self.book.define_and(name, first, second)

    def define_or(self, name, first, second):
        return self.book.define_or(name, first, second)

    def define_not(self, name, other):
        return self.book.define_not(name, other)

    def set_readable(self, path, readable):
        return self.tree.set_readable(path, readable)

    def unreadable_under(self, root):
        return self.tree.unreadable_under(root)
