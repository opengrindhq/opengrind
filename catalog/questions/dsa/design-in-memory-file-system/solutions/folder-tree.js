class FileSystem {
    constructor() {
        this.root = { folders: new Map(), files: new Map() };
    }

    split(path) {
        return path.split("/").filter((part) => part.length > 0);
    }

    folderAt(parts, count) {
        let node = this.root;
        for (let i = 0; i < count; i++) node = node.folders.get(parts[i]);
        return node;
    }

    ls(path) {
        const parts = this.split(path);
        if (parts.length > 0) {
            const last = parts[parts.length - 1];
            if (this.folderAt(parts, parts.length - 1).files.has(last)) return [last];
        }
        const node = this.folderAt(parts, parts.length);
        return [...node.folders.keys(), ...node.files.keys()].sort();
    }

    mkdir(path) {
        let node = this.root;
        for (const part of this.split(path)) {
            if (!node.folders.has(part)) node.folders.set(part, { folders: new Map(), files: new Map() });
            node = node.folders.get(part);
        }
    }

    addContentToFile(filePath, content) {
        const parts = this.split(filePath);
        const holder = this.folderAt(parts, parts.length - 1);
        const name = parts[parts.length - 1];
        holder.files.set(name, (holder.files.get(name) || "") + content);
    }

    readContentFromFile(filePath) {
        const parts = this.split(filePath);
        return this.folderAt(parts, parts.length - 1).files.get(parts[parts.length - 1]);
    }
}
