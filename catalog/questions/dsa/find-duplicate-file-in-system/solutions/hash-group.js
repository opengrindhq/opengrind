/**
 * @param {string[]} paths
 * @return {string[][]}
 */
function findDuplicate(paths) {
    const piles = new Map();
    for (const line of paths) {
        const [directory, ...files] = line.split(" ");
        for (const item of files) {
            const open = item.indexOf("(");
            const name = item.slice(0, open);
            const path = directory + "/" + name;
            const content = item.slice(open + 1, -1); // drop the closing bracket
            if (!piles.has(content)) piles.set(content, []);
            piles.get(content).push(path);
        }
    }
    const result = [];
    for (const pile of piles.values()) {
        if (pile.length > 1) result.push(pile);
    }
    return result;
}
