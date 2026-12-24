class FileSystem:
    def __init__(self):
        self.folders = {"/"}
        self.contents = {}

    def ls(self, path):
        if path in self.contents:
            return [path.rsplit("/", 1)[1]]
        prefix = "/" if path == "/" else path + "/"
        paths = list(self.folders) + list(self.contents)
        names = []
        for stored in paths:
            below = stored != path and stored.startswith(prefix)
            rest = stored[len(prefix):] if below else ""
            direct = below and "/" not in rest  # a slash means it sits deeper
            if direct:
                names.append(rest)
        return sorted(names)

    def mkdir(self, path):
        parts = path.split("/")[1:]
        for i in range(1, len(parts) + 1):
            self.folders.add("/" + "/".join(parts[:i]))

    def add_content_to_file(self, file_path, content):
        self.contents[file_path] = self.contents.get(file_path, "") + content

    def read_content_from_file(self, file_path):
        return self.contents[file_path]
