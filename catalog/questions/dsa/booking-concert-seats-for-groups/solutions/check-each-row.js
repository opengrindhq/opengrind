class ConcertHall {
    constructor(n, m) {
        this.m = m;
        this.nextFree = new Array(n).fill(0);  // each row's empty seats run from nextFree[r] to the last seat
    }

    gather(k, maxRow) {
        for (let r = 0; r <= maxRow; r++) {
            const seat = this.nextFree[r];
            if (this.m - seat >= k) {
                this.nextFree[r] += k;
                return [r, seat];
            }
        }
        return [];
    }

    scatter(k, maxRow) {
        let empty = 0;
        for (let r = 0; r <= maxRow; r++) empty += this.m - this.nextFree[r];
        if (empty < k) return false;
        let need = k;
        for (let r = 0; need > 0; r++) {
            const take = Math.min(need, this.m - this.nextFree[r]);
            this.nextFree[r] += take;
            need -= take;
        }
        return true;
    }
}
