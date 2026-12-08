from file_tree import FileTree


class FileSystem:
    """The class the tests call. It only passes calls along to the tree."""

    def __init__(self):
        self.tree = FileTree()

    def mkdir(self, path):
        return self.tree.mkdir(path)

    def write_file(self, path, content):
        return self.tree.write_file(path, content)

    def read_file(self, path):
        return self.tree.read_file(path)

    def ls(self, path):
        return self.tree.list(path)

    def remove(self, path):
        return self.tree.remove(path)

    def move(self, source, target):
        return self.tree.move(source, target)

    def size(self, path):
        return self.tree.size(path)

    def find(self, path, name):
        return self.tree.find(path, name)
