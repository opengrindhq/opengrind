/**
 * @param {string[][]} paths
 * @return {string[][]}
 */
function deleteDuplicateFolder(paths) {
    // A folder is {kids: Map(name -> folder), label}. Empty folders keep label 0.
    const top = new Map();
    for (const path of paths) {
        let kids = top;
        for (const name of path) {
            if (!kids.has(name)) kids.set(name, { kids: new Map(), label: 0 });
            kids = kids.get(name).kids;
        }
    }
    const labelIds = new Map();
    const counts = new Map();
    const labelOf = (folder) => {
        if (folder.kids.size === 0) return 0;
        let key = "";
        for (const name of [...folder.kids.keys()].sort()) {
            key += name + "#" + labelOf(folder.kids.get(name)) + ",";
        }
        let id = labelIds.get(key);
        if (id === undefined) {
            id = labelIds.size + 1;
            labelIds.set(key, id);
        }
        folder.label = id;
        counts.set(id, (counts.get(id) || 0) + 1);
        return id;
    };
    for (const child of top.values()) labelOf(child);
    const kept = [];
    const collect = (kids, prefix) => {
        for (const [name, child] of kids) {
            if (child.kids.size > 0 && counts.get(child.label) > 1) continue;
            const path = [...prefix, name];
            kept.push(path);
            collect(child.kids, path);
        }
    };
    collect(top, []);
    return kept;
}
