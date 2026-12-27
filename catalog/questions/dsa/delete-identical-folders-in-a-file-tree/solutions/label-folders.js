class Folder {
    constructor(name) {
        this.name = name;
        this.kids = new Map(); // subfolder name -> Folder
        this.label = 0;
    }
}

/**
 * @param {string[][]} paths
 * @return {string[][]}
 */
function deleteDuplicateFolder(paths) {
    const top = new Folder("/");
    for (const path of paths) {
        let folder = top;
        for (const name of path) {
            if (!folder.kids.has(name)) folder.kids.set(name, new Folder(name));
            folder = folder.kids.get(name);
        }
    }

    const labels = new Map(); // what a folder holds, as text -> its label
    const counts = new Map(); // label -> how many folders have it; empty folders are not counted
    const labelOf = (folder) => {
        if (folder.kids.size === 0) {
            folder.label = 0;
            return 0;
        }
        const parts = [];
        for (const name of [...folder.kids.keys()].sort()) {
            parts.push(name + ":" + labelOf(folder.kids.get(name)));
        }
        const key = parts.join(" ");
        if (!labels.has(key)) labels.set(key, labels.size + 1);
        folder.label = labels.get(key);
        counts.set(folder.label, (counts.get(folder.label) || 0) + 1);
        return folder.label;
    };
    for (const child of top.kids.values()) labelOf(child);

    const kept = [];
    const collect = (folder, prefix) => {
        for (const child of folder.kids.values()) {
            const copies = counts.get(child.label) || 0;
            if (copies > 1) continue;
            const path = [...prefix, child.name];
            kept.push(path);
            collect(child, path);
        }
    };
    collect(top, []);
    return kept;
}
