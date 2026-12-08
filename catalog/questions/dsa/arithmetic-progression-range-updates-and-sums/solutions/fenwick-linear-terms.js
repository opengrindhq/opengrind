class ProgressionArray {
    constructor(arr) {
        this.n = arr.length;
        this.prefix = new Array(this.n + 1).fill(0);
        for (let i = 0; i < this.n; i++) {
            this.prefix[i + 1] = this.prefix[i] + arr[i];
        }
        this.sa = new Array(this.n + 2).fill(0);
        this.sb = new Array(this.n + 2).fill(0);
        this.sc = new Array(this.n + 2).fill(0);
        this.sd = new Array(this.n + 2).fill(0);
    }

    _add(tree, i, v) {
        for (; i < tree.length; i += i & -i) {
            tree[i] += v;
        }
    }

    _query(tree, i) {
        let s = 0;
        for (; i > 0; i -= i & -i) {
            s += tree[i];
        }
        return s;
    }

    _point(j, da, db) {
        this._add(this.sa, j, da);
        this._add(this.sb, j, j * da);
        this._add(this.sc, j, db);
        this._add(this.sd, j, (j * (j - 1) / 2) * db);
    }

    update(l, r, val) {
        const a = val - l;
        this._point(l, a, 1);
        this._point(r + 1, -a, -1);
    }

    _prefixTotal(x) {
        const t = x * (x + 1) / 2;
        return this.prefix[x] + (x + 1) * this._query(this.sa, x) - this._query(this.sb, x)
            + t * this._query(this.sc, x) - this._query(this.sd, x);
    }

    rangeSum(l, r) {
        return this._prefixTotal(r) - this._prefixTotal(l - 1);
    }
}
