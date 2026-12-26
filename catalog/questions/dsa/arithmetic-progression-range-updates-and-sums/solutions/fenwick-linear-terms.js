class ProgressionArray {
    constructor(arr) {
        this.n = arr.length;
        this.prefix = new Array(this.n + 1).fill(0);
        for (let i = 0; i < this.n; i++) {
            this.prefix[i + 1] = this.prefix[i] + arr[i];
        }
        this.constantSum = new Array(this.n + 2).fill(0);
        // These sums can pass 2^53, where a plain number stops being exact, so they are BigInt.
        this.constantAway = new BigInt64Array(this.n + 2);
        this.positionSum = new Array(this.n + 2).fill(0);
        this.positionAway = new Array(this.n + 2).fill(0);
    }

    // Each of the four is a Fenwick tree over the positions where changes were made.
    _add(tree, i, v) {
        for (; i < tree.length; i += i & -i) {
            tree[i] += v;
        }
    }

    _query(tree, i) {
        let s = tree[0]; // always zero, of the kind this tree holds
        for (; i > 0; i -= i & -i) {
            s += tree[i];
        }
        return s;
    }

    _point(j, da, db) {
        this._add(this.constantSum, j, da);
        this._add(this.constantAway, j, BigInt(j * da));
        this._add(this.positionSum, j, db);
        this._add(this.positionAway, j, (j * (j - 1) / 2) * db);
    }

    update(l, r, val) {
        const a = val - l;
        this._point(l, a, 1);
        this._point(r + 1, -a, -1);
    }

    _prefixTotal(x) {
        // Count every change from position 0, then take away the positions before it.
        const cells = x + 1;
        const t = x * (x + 1) / 2;
        const cSum = this._query(this.constantSum, x);
        const cAway = this._query(this.constantAway, x);
        const pSum = this._query(this.positionSum, x);
        const pAway = this._query(this.positionAway, x);
        const constantPart = Number(BigInt(cells) * BigInt(cSum) - cAway);
        const positionPart = t * pSum - pAway;
        const total = this.prefix[x] + constantPart + positionPart;
        return total;
    }

    rangeSum(l, r) {
        const upToR = this._prefixTotal(r);
        const beforeL = this._prefixTotal(l - 1);
        return upToR - beforeL;
    }
}
