class SnapshotArray {
    constructor(length) {
        this.snapCount = 0;  // sets are recorded under the snap that comes next
        this.snapIds = Array.from({ length }, () => [0]);
        this.values = Array.from({ length }, () => [0]);
    }

    set(index, val) {
        const ids = this.snapIds[index];
        const last = ids.length - 1;
        if (ids[last] === this.snapCount) {
            this.values[index][last] = val;
        } else {
            ids.push(this.snapCount);
            this.values[index].push(val);
        }
    }

    snap() {
        this.snapCount++;
        return this.snapCount - 1;
    }

    get(index, snapId) {
        const ids = this.snapIds[index];
        // the last position whose snap id is at or before snapId
        let lo = 0, hi = ids.length - 1;
        while (lo < hi) {
            const mid = Math.floor((lo + hi + 1) / 2);
            if (ids[mid] <= snapId) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return this.values[index][lo];
    }
}
