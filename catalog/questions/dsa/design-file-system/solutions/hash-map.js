class FileSystem {
    constructor() {
        this.values = new Map(); // full path -> value
    }

    createPath(path, value) {
        if (this.values.has(path)) return false;
        const cut = path.lastIndexOf("/");
        const parent = cut === 0 ? "/" : path.slice(0, cut);
        if (parent !== "/" && !this.values.has(parent)) return false;
        this.values.set(path, value);
        return true;
    }

    get(path) {
        return this.values.has(path) ? this.values.get(path) : -1;
    }
}
