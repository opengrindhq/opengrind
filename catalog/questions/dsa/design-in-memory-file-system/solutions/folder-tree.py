class FileSystem:
    def __init__(self):
        self.root = {"folders": {}, "files": {}}

    def split(self, path):
        return [part for part in path.split("/") if part]

    def folder_at(self, names):
        node = self.root
        for name in names:
            node = node["folders"][name]
        return node

    def child(self, parent, name):
        missing = name not in parent["folders"]
        if missing:
            below = parent["folders"][name] = {"folders": {}, "files": {}}
        else:
            below = parent["folders"][name]
        return below

    def ls(self, path):
        names = self.split(path)
        if names:
            above, last = self.folder_at(names[:-1]), names[-1]
            if last in above["files"]:
                return [last]
        folder = self.folder_at(names)
        return sorted(list(folder["folders"]) + list(folder["files"]))

    def mkdir(self, path):
        names = self.split(path)
        here = self.root
        for name in names:
            here = self.child(here, name)

    def add_content_to_file(self, file_path, content):
        names = self.split(file_path)
        holder, file = self.folder_at(names[:-1]), names[-1]
        old = holder["files"].get(file, "")
        holder["files"][file] = old + content

    def read_content_from_file(self, file_path):
        names = self.split(file_path)
        holder, file = self.folder_at(names[:-1]), names[-1]
        return holder["files"][file]
