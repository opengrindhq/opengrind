// Entries are [cost, row, column]. The smallest cost is at index 0.
function heapPush(heap, entry) {
    let i = heap.length;
    heap.push(entry);
    while (i > 0) {
        const parent = (i - 1) >> 1;
        if (heap[parent][0] <= entry[0]) break;
        heap[i] = heap[parent];
        i = parent;
    }
    heap[i] = entry;
}

function heapPop(heap) {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length > 0) {
        let i = 0;
        while (true) {
            let child = 2 * i + 1;
            if (child >= heap.length) break;
            if (child + 1 < heap.length && heap[child + 1][0] < heap[child][0]) child++;
            if (heap[child][0] >= last[0]) break;
            heap[i] = heap[child];
            i = child;
        }
        heap[i] = last;
    }
    return top;
}

/**
 * @param {number[]} startPos
 * @param {number[]} homePos
 * @param {number[]} rowCosts
 * @param {number[]} colCosts
 * @return {number}
 */
function cheapestTripHome(startPos, homePos, rowCosts, colCosts) {
    const rows = rowCosts.length, cols = colCosts.length;
    const INF = 2147483647;
    // best[r][c] is the cheapest known cost to reach that cell.
    const best = Array.from({ length: rows }, () => new Array(cols).fill(INF));
    best[startPos[0]][startPos[1]] = 0;
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    const heap = [];
    heapPush(heap, [0, startPos[0], startPos[1]]);
    while (heap.length > 0) {
        const [cost, r, c] = heapPop(heap);
        if (r === homePos[0] && c === homePos[1]) return cost;
        // An older, dearer entry for a cell that was already taken.
        if (cost > best[r][c]) continue;
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            // A move up or down pays for the row it enters. A move left or right pays for the column.
            const price = nc === c ? rowCosts[nr] : colCosts[nc];
            const reach = cost + price;
            if (reach < best[nr][nc]) {
                best[nr][nc] = reach;
                heapPush(heap, [reach, nr, nc]);
            }
        }
    }
    return -1;
}
