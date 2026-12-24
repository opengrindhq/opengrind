class TreeAncestor {
    /**
     * @param {number} n
     * @param {number[]} parent
     */
    constructor(n, parent) {
        this.parent = parent;
    }

    /**
     * @param {number} node
     * @param {number} k
     * @return {number}
     */
    getKthAncestor(node, k) {
        for (let step = 1; step <= k; step++) {
            node = this.parent[node];
            if (node === -1) break;
        }
        return node;
    }
}
