// Each level of the table holds the node 2^j steps above every node, or -1 if the climb passes the root.
class TreeAncestor {
    /**
     * @param {number} n
     * @param {number[]} parent
     */
    constructor(n, parent) {
        let levels = 1;
        while (2 ** levels <= n) levels++;
        this.up = [parent.slice()];
        for (let j = 1; j < levels; j++) {
            const prev = this.up[j - 1];
            const level = new Array(n);
            for (let v = 0; v < n; v++) {
                const mid = prev[v]; // halfway there
                level[v] = mid === -1 ? -1 : prev[mid];
            }
            this.up.push(level);
        }
    }

    /**
     * @param {number} node
     * @param {number} k
     * @return {number}
     */
    getKthAncestor(node, k) {
        for (let j = 0; k !== 0 && node !== -1; j++, k >>= 1) {
            const here = node;
            const digit = k & 1;
            if (digit) node = this.up[j][here];
        }
        return node;
    }
}
