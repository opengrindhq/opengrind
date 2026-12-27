const DR = [1, 2, 2, 1, -1, -2, -2, -1];
const DC = [2, 1, -1, -2, -2, -1, 1, 2];

class KnightRoutes {
    constructor(rows, cols) {
        this.rows = rows;
        this.cols = cols;
    }

    shortestLength(start, target) {
        const { dist } = this.search(start);
        return dist[target];
    }

    shortestPath(start, target) {
        const { dist, parents } = this.search(start);
        if (dist[target] < 0) return [];
        const path = [target];
        while (path[path.length - 1] !== start) path.push(parents[path[path.length - 1]][0]);
        return path.reverse();
    }

    allShortestPaths(start, target) {
        const { dist, parents } = this.search(start);
        const result = [];
        if (dist[target] >= 0) this.walk(start, target, [], parents, result);
        return result;
    }

    walk(start, square, backward, parents, result) {
        backward.push(square);
        if (square === start) {
            result.push(backward.slice().reverse());
        } else {
            for (const p of parents[square]) this.walk(start, p, backward, parents, result);
        }
        backward.pop();
    }

    search(start) {
        const size = this.rows * this.cols;
        const dist = new Array(size).fill(-1);
        const parents = Array.from({ length: size }, () => []);
        dist[start] = 0;
        const queue = [start];
        for (let head = 0; head < queue.length; head++) {
            const square = queue[head];
            const r = Math.floor(square / this.cols), c = square % this.cols;
            const moves = dist[square] + 1;
            for (let k = 0; k < 8; k++) {
                const nr = r + DR[k], nc = c + DC[k];
                if (nr < 0 || nr >= this.rows || nc < 0 || nc >= this.cols) continue;
                const nxt = nr * this.cols + nc;
                if (dist[nxt] === -1) {
                    dist[nxt] = moves;
                    parents[nxt].push(square);
                    queue.push(nxt);
                } else if (dist[nxt] === moves) {
                    parents[nxt].push(square);
                }
            }
        }
        return { dist, parents };
    }
}
