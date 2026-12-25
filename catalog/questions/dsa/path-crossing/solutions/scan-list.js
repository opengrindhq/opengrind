/**
 * @param {string} path
 * @return {boolean}
 */
function isPathCrossing(path) {
    let x = 0, y = 0;
    const visited = [[0, 0]];
    for (const move of path) {
        if (move === "N") y++;
        else if (move === "S") y--;
        else if (move === "E") x++;
        else x--;
        for (let j = 0; j < visited.length; j++) {
            if (visited[j][0] === x && visited[j][1] === y) return true;
        }
        visited.push([x, y]);
    }
    return false;
}
