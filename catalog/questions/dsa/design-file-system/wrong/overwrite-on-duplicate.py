class FileSystem:
    # Wrong on purpose: a create on an existing path replaces its value and reports success.
    def __init__(self):
        self.values = {}

    def create_path(self, path, value):
        parent = path.rsplit("/", 1)[0] or "/"
        if parent != "/" and parent not in self.values:
            return False
        self.values[path] = value
        return True

    def get(self, path):
        return self.values.get(path, -1)
