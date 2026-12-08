class FileSystem:
    def __init__(self):
        self.root = {"folders": {}, "files": {}}

    def _split(self, path):
        return [part for part in path.split("/") if part]

    def _folder(self, parts):
        node = self.root
        for part in parts:
            node = node["folders"][part]
        return node

    def ls(self, path):
        parts = self._split(path)
        if parts and parts[-1] in self._folder(parts[:-1])["files"]:
            return [parts[-1]]
        folder = self._folder(parts)
        return sorted(list(folder["folders"]) + list(folder["files"]))

    def mkdir(self, path):
        node = self.root
        for part in self._split(path):
            node = node["folders"].setdefault(part, {"folders": {}, "files": {}})

    def add_content_to_file(self, file_path, content):
        parts = self._split(file_path)
        holder = self._folder(parts[:-1])
        holder["files"][parts[-1]] = holder["files"].get(parts[-1], "") + content

    def read_content_from_file(self, file_path):
        parts = self._split(file_path)
        return self._folder(parts[:-1])["files"][parts[-1]]
