class FileSystem:
    def __init__(self):
        self.history = []

    def _replay(self):
        table = {}
        for path, value in self.history:
            parent = path.rsplit("/", 1)[0] or "/"
            if parent == "/" or parent in table:
                table[path] = value
        return table

    def create_path(self, path, value):
        table = self._replay()
        if path in table:
            return False
        parent = path.rsplit("/", 1)[0] or "/"
        if parent != "/" and parent not in table:
            return False
        self.history.append((path, value))
        return True

    def get(self, path):
        return self._replay().get(path, -1)
