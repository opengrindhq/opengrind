class FileSystem:
    # Wrong on purpose: never checks that the path above the new one exists.
    def __init__(self):
        self.values = {}

    def create_path(self, path, value):
        if path in self.values:
            return False
        self.values[path] = value
        return True

    def get(self, path):
        return self.values.get(path, -1)
