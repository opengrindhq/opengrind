class FileSystem {
    constructor() {
        this.folders = new Set(["/"]);
        this.contents = new Map();
    }

    ls(path) {
        if (this.contents.has(path)) return [path.slice(path.lastIndexOf("/") + 1)];
        const prefix = path === "/" ? "/" : path + "/";
        const paths = [...this.folders, ...this.contents.keys()];
        const names = [];
        for (const stored of paths) {
            const below = stored !== path && stored.startsWith(prefix);
            const rest = below ? stored.slice(prefix.length) : "";
            const direct = below && !rest.includes("/"); // a slash means it sits deeper
            if (direct) names.push(rest);
        }
        return names.sort();
    }

    mkdir(path) {
        for (let i = 1; i < path.length; i++) {
            if (path[i] === "/") this.folders.add(path.slice(0, i));
        }
        this.folders.add(path);
    }

    addContentToFile(filePath, content) {
        this.contents.set(filePath, (this.contents.get(filePath) || "") + content);
    }

    readContentFromFile(filePath) {
        return this.contents.get(filePath);
    }
}
