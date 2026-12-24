class FileSystem:
    def __init__(self):
        self.values = {}  # full path -> value

    def create_path(self, path, value):
        if path in self.values:
            return False
        cut = path.rfind("/")
        parent = "/" if cut == 0 else path[:cut]
        if parent != "/" and parent not in self.values:
            return False
        self.values[path] = value
        return True

    def get(self, path):
        return self.values.get(path, -1)
