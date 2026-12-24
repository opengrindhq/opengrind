class FileSystem:
    def __init__(self):
        self.history = []  # (path, value) of every create that worked, in order

    def _parent_of(self, path):
        cut = path.rfind("/")
        return "/" if cut == 0 else path[:cut]

    def _replay(self):
        table = {}
        for path, value in self.history:
            parent = self._parent_of(path)
            if parent == "/" or parent in table:
                table[path] = value
        return table

    def create_path(self, path, value):
        table = self._replay()
        if path in table:
            return False
        parent = self._parent_of(path)
        if parent != "/" and parent not in table:
            return False
        self.history.append((path, value))
        return True

    def get(self, path):
        table = self._replay()
        return table.get(path, -1)
