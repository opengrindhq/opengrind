class FileSystem:
    # Wrong on purpose: a listing comes back in the order the names were made, not sorted.
    def __init__(self):
        self.folders = ["/"]
        self.contents = {}

    def ls(self, path):
        if path in self.contents:
            return [path.rsplit("/", 1)[1]]
        prefix = "/" if path == "/" else path + "/"
        names = []
        for p in self.folders + list(self.contents):
            if p != path and p.startswith(prefix):
                rest = p[len(prefix):]
                if "/" not in rest and rest not in names:
                    names.append(rest)
        return names

    def mkdir(self, path):
        parts = path.split("/")[1:]
        for i in range(1, len(parts) + 1):
            folder = "/" + "/".join(parts[:i])
            if folder not in self.folders:
                self.folders.append(folder)

    def add_content_to_file(self, file_path, content):
        self.contents[file_path] = self.contents.get(file_path, "") + content

    def read_content_from_file(self, file_path):
        return self.contents[file_path]
