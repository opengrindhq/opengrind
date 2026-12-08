/**
 * @param {string} path
 * @return {boolean}
 */
function isPathCrossing(path) {
    let x = 0, y = 0;
    const visited = new Set(["0,0"]);
    for (const move of path) {
        if (move === "N") y++;
        else if (move === "S") y--;
        else if (move === "E") x++;
        else x--;
        const key = `${x},${y}`;
        if (visited.has(key)) return true;
        visited.add(key);
    }
    return false;
}
