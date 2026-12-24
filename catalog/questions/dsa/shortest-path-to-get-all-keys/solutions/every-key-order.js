/**
 * @param {string[]} grid
 * @return {number}
 */
function shortestPathAllKeys(grid) {
    const rows = grid.length, cols = grid[0].length;
    let start = null;
    const keyCells = new Map();
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            const ch = grid[r][c];
            if (ch === "@") {
                start = [r, c];
            } else if (ch >= "a" && ch <= "z") {
                keyCells.set(ch, [r, c]);
            }
        }
    }
    const order = [...keyCells.keys()].sort();
    let best = -1;
    // Try every order of picking up the keys; walk to each key in turn with a plain search.
    do {
        let here = start;
        const held = new Set();
        let total = 0;
        for (const key of order) {
            const steps = walk(grid, here, keyCells.get(key), held);
            if (steps === null) {
                total = null;
                break;
            }
            total += steps;
            held.add(key);
            here = keyCells.get(key);
        }
        if (total !== null && (best === -1 || total < best)) best = total;
    } while (nextOrder(order));
    return best;
}

// Fewest steps from source to target, passing only locks whose keys are in held; null when there is no way.
function walk(grid, source, target, held) {
    const rows = grid.length, cols = grid[0].length;
    const dist = Array.from({ length: rows }, () => new Array(cols).fill(-1));
    dist[source[0]][source[1]] = 0;
    const queue = [source];
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        if (r === target[0] && c === target[1]) return dist[r][c];
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const ch = grid[nr][nc];
            if (ch === "#") continue;
            if (ch >= "A" && ch <= "Z" && !held.has(ch.toLowerCase())) continue;
            if (dist[nr][nc] === -1) {
                dist[nr][nc] = dist[r][c] + 1;
                queue.push([nr, nc]);
            }
        }
    }
    return null;
}

// Change order to the next one in alphabetical order; false when it was the last.
function nextOrder(order) {
    let i = order.length - 2;
    while (i >= 0 && order[i] > order[i + 1]) i--;
    if (i < 0) return false;
    let j = order.length - 1;
    while (order[j] < order[i]) j--;
    [order[i], order[j]] = [order[j], order[i]];
    for (let left = i + 1, right = order.length - 1; left < right; left++, right--) {
        [order[left], order[right]] = [order[right], order[left]];
    }
    return true;
}
