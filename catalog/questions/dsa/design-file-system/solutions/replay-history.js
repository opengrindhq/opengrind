class FileSystem {
    constructor() {
        this.history = []; // [path, value] of every create that worked, in order
    }

    parentOf(path) {
        const cut = path.lastIndexOf("/");
        return cut === 0 ? "/" : path.slice(0, cut);
    }

    replay() {
        const table = new Map();
        for (const [path, value] of this.history) {
            const parent = this.parentOf(path);
            if (parent === "/" || table.has(parent)) table.set(path, value);
        }
        return table;
    }

    createPath(path, value) {
        const table = this.replay();
        if (table.has(path)) return false;
        const parent = this.parentOf(path);
        if (parent !== "/" && !table.has(parent)) return false;
        this.history.push([path, value]);
        return true;
    }

    get(path) {
        const table = this.replay();
        return table.has(path) ? table.get(path) : -1;
    }
}
