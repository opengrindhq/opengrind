class SnapshotArray {
    constructor(length) {
        this.snaps = 0;  // sets are recorded under the snap that comes next
        this.ids = Array.from({ length }, () => [0]);
        this.vals = Array.from({ length }, () => [0]);
    }

    set(index, val) {
        const snapIds = this.ids[index];
        const values = this.vals[index];
        const last = snapIds.length - 1;
        if (snapIds[last] === this.snaps) {
            values[last] = val;
        } else {
            snapIds.push(this.snaps);
            values.push(val);
        }
    }

    snap() {
        return this.snaps++;
    }

    get(index, snapId) {
        const snapIds = this.ids[index];
        // the last position whose snap id is at or before snapId
        let lo = 0, hi = snapIds.length - 1;
        while (lo < hi) {
            const mid = (lo + hi + 1) >> 1;
            if (snapIds[mid] <= snapId) lo = mid;
            else hi = mid - 1;
        }
        return this.vals[index][lo];
    }
}
