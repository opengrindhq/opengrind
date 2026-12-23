/**
 * @param {string[]} paths
 * @return {string[][]}
 */
function findDuplicate(paths) {
    const files = [];
    for (const line of paths) {
        const [directory, ...items] = line.split(" ");
        for (const item of items) {
            const open = item.indexOf("(");
            files.push([directory + "/" + item.slice(0, open), item.slice(open + 1, -1)]); // drop the closing bracket
        }
    }
    const groups = [];
    const taken = new Set();
    for (let i = 0; i < files.length; i++) {
        if (taken.has(i)) continue; // already in an earlier file's group
        const first = i;
        const [path, content] = files[first];
        const group = [path];
        for (let j = first + 1; j < files.length; j++) {
            if (files[j][1] === content) {
                group.push(files[j][0]);
                taken.add(j);
            }
        }
        if (group.length > 1) groups.push(group);
    }
    return groups;
}
