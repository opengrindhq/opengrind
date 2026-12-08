/**
 * @param {string[]} paths
 * @return {string[][]}
 */
function findDuplicate(paths) {
    const byContent = new Map();
    for (const line of paths) {
        const [directory, ...items] = line.split(" ");
        for (const item of items) {
            const open = item.indexOf("(");
            const name = item.slice(0, open);
            const content = item.slice(open + 1, -1);
            if (!byContent.has(content)) byContent.set(content, []);
            byContent.get(content).push(directory + "/" + name);
        }
    }
    const result = [];
    for (const group of byContent.values()) {
        if (group.length > 1) result.push(group);
    }
    return result;
}
