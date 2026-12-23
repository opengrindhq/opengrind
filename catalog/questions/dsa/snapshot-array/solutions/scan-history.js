class SnapshotArray {
    constructor(length) {
        this.snapCount = 0;  // sets are recorded under the snap that comes next
        this.history = Array.from({ length }, () => [[0, 0]]);
    }

    set(index, val) {
        const past = this.history[index];
        const last = past[past.length - 1];
        if (last[0] === this.snapCount) {
            last[1] = val;
        } else {
            past.push([this.snapCount, val]);
        }
    }

    snap() {
        this.snapCount++;
        return this.snapCount - 1;
    }

    get(index, snapId) {
        const past = this.history[index];
        for (let pos = past.length - 1; pos >= 0; pos--) {
            const [takenAt, val] = past[pos];
            if (takenAt <= snapId) return val;
        }
        return 0;
    }
}
