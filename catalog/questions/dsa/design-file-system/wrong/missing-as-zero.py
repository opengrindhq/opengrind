class FileSystem:
    # Wrong on purpose: a path that does not exist reads as 0 instead of -1.
    def __init__(self):
        self.values = {}

    def create_path(self, path, value):
        parent = path.rsplit("/", 1)[0] or "/"
        if path in self.values or (parent != "/" and parent not in self.values):
            return False
        self.values[path] = value
        return True

    def get(self, path):
        return self.values.get(path, 0)
