class FileSystem:
    # Wrong on purpose: mkdir makes only the last folder and forgets the ones above it.
    def __init__(self):
        self.folders = {"/"}
        self.contents = {}

    def ls(self, path):
        if path in self.contents:
            return [path.rsplit("/", 1)[1]]
        prefix = "/" if path == "/" else path + "/"
        names = set()
        for p in list(self.folders) + list(self.contents):
            if p != path and p.startswith(prefix):
                rest = p[len(prefix):]
                if "/" not in rest:
                    names.add(rest)
        return sorted(names)

    def mkdir(self, path):
        self.folders.add(path)

    def add_content_to_file(self, file_path, content):
        self.contents[file_path] = self.contents.get(file_path, "") + content

    def read_content_from_file(self, file_path):
        return self.contents[file_path]
