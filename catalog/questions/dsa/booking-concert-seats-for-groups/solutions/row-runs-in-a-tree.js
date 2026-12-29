class ConcertHall {
    constructor(n, m) {
        this.m = m;
        this.size = 1;
        while (this.size < n) this.size *= 2;
        this.nextFree = new Array(n).fill(0);  // each row's empty seats run from nextFree[r] to the last seat
        this.firstOpen = 0;
        this.best = new Array(2 * this.size).fill(0);   // the longest empty run in one row, over a range of rows
        this.total = new Array(2 * this.size).fill(0);  // the empty seats over a range of rows
        for (let r = 0; r < n; r++) {
            this.best[this.size + r] = m;
            this.total[this.size + r] = m;
        }
        for (let i = this.size - 1; i >= 1; i--) this.pull(i);
    }

    gather(k, maxRow) {
        const r = this.firstFit(1, 0, this.size - 1, k, maxRow);
        if (r === -1) return [];
        const seat = this.nextFree[r];
        this.nextFree[r] += k;
        this.setRow(r);
        return [r, seat];
    }

    scatter(k, maxRow) {
        if (this.emptyUpTo(maxRow) < k) return false;
        let need = k;
        while (need > 0) {
            while (this.nextFree[this.firstOpen] === this.m) this.firstOpen++;
            const take = Math.min(need, this.m - this.nextFree[this.firstOpen]);
            this.nextFree[this.firstOpen] += take;
            need -= take;
            this.setRow(this.firstOpen);
        }
        return true;
    }

    pull(i) {
        this.best[i] = Math.max(this.best[2 * i], this.best[2 * i + 1]);
        this.total[i] = this.total[2 * i] + this.total[2 * i + 1];
    }

    setRow(r) {
        const i = this.size + r;
        this.best[i] = this.total[i] = this.m - this.nextFree[r];
        for (let j = Math.floor(i / 2); j >= 1; j = Math.floor(j / 2)) this.pull(j);
    }

    // The smallest row in lo..hi, at most limit, with k empty seats in a run. Returns -1 if there is none.
    firstFit(node, lo, hi, k, limit) {
        const longest = this.best[node];
        if (lo > limit || longest < k) return -1;
        if (lo === hi) return lo;
        const mid = (lo + hi) >> 1;
        let found = this.firstFit(2 * node, lo, mid, k, limit);
        if (found === -1) found = this.firstFit(2 * node + 1, mid + 1, hi, k, limit);
        return found;
    }

    // The empty seats in rows 0 to limit.
    emptyUpTo(limit) {
        let lo = this.size, hi = this.size + limit + 1;
        let sum = 0;
        while (lo < hi) {
            if (lo & 1) sum += this.total[lo++];
            if (hi & 1) sum += this.total[--hi];
            lo >>= 1;
            hi >>= 1;
        }
        return sum;
    }
}
