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
            this.up.push(prev.map((p) => (p === -1 ? -1 : prev[p])));
        }
    }

    /**
     * @param {number} node
     * @param {number} k
     * @return {number}
     */
    getKthAncestor(node, k) {
        for (let j = 0; k !== 0 && node !== -1; j++, k >>= 1) {
            if (k & 1) node = this.up[j][node];
        }
        return node;
    }
}
