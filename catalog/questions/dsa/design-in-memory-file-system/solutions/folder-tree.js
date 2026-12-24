class FileSystem {
    constructor() {
        this.root = this.newFolder();
    }

    newFolder() {
        return { folders: new Map(), files: new Map() };
    }

    split(path) {
        return path.split("/").filter((part) => part.length > 0);
    }

    folderAt(names, count) {
        let node = this.root;
        for (let i = 0; i < count; i++) node = node.folders.get(names[i]);
        return node;
    }

    child(parent, name) {
        const missing = !parent.folders.has(name);
        if (missing) parent.folders.set(name, this.newFolder());
        const below = parent.folders.get(name);
        return below;
    }

    ls(path) {
        const names = this.split(path);
        if (names.length > 0) {
            const above = this.folderAt(names, names.length - 1);
            const last = names[names.length - 1];
            if (above.files.has(last)) return [last];
        }
        const folder = this.folderAt(names, names.length);
        return [...folder.folders.keys(), ...folder.files.keys()].sort();
    }

    mkdir(path) {
        const names = this.split(path);
        let here = this.root;
        for (const name of names) here = this.child(here, name);
    }

    addContentToFile(filePath, content) {
        const names = this.split(filePath);
        const holder = this.folderAt(names, names.length - 1);
        const file = names[names.length - 1];
        const old = holder.files.get(file) || "";
        holder.files.set(file, old + content);
    }

    readContentFromFile(filePath) {
        const names = this.split(filePath);
        const holder = this.folderAt(names, names.length - 1);
        const file = names[names.length - 1];
        return holder.files.get(file);
    }
}
