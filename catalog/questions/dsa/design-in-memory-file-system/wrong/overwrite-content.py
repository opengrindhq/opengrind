class FileSystem:
    # Wrong on purpose: a write replaces the text already in the file instead of adding to it.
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
        parts = path.split("/")[1:]
        for i in range(1, len(parts) + 1):
            self.folders.add("/" + "/".join(parts[:i]))

    def add_content_to_file(self, file_path, content):
        self.contents[file_path] = content

    def read_content_from_file(self, file_path):
        return self.contents[file_path]
