// JavaScript has no built-in heap or sorted set, so this keeps a binary min-heap and a sorted array of seats.
class ExamRoom {
    /**
     * @param {number} n
     */
    constructor(n) {
        this.n = n;
        this.students = [];     // seats taken, ascending
        this.heap = [];         // candidate gaps as [-distance, seat, left, right]
        this.live = new Set();  // open gaps, keyed "left,right"
    }

    /**
     * @return {number}
     */
    seat() {
        let left = -1, right = this.n, p = 0;
        if (this.students.length > 0) {
            for (;;) {
                const [, seat, l, r] = this.heapPop();
                if (this.live.has(`${l},${r}`)) {
                    left = l;
                    right = r;
                    p = seat;
                    break;
                }
            }
            this.live.delete(`${left},${right}`);
        }
        this.students.splice(this.lowerBound(p), 0, p);
        this.offer(left, p);
        this.offer(p, right);
        return p;
    }

    /**
     * @param {number} p
     * @return {void}
     */
    leave(p) {
        const i = this.lowerBound(p);
        const left = i > 0 ? this.students[i - 1] : -1;
        const right = i + 1 < this.students.length ? this.students[i + 1] : this.n;
        this.students.splice(i, 1);
        this.live.delete(`${left},${p}`);
        this.live.delete(`${p},${right}`);
        this.offer(left, right);
    }

    // Index of the first seat taken that is at least p.
    lowerBound(p) {
        let lo = 0, hi = this.students.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (this.students[mid] < p) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    offer(left, right) {
        if (left === -1 && right === this.n) return;
        let seat, dist;
        if (left === -1) {
            if (right === 0) return;
            seat = 0;
            dist = right;
        } else if (right === this.n) {
            if (left === this.n - 1) return;
            seat = this.n - 1;
            dist = this.n - 1 - left;
        } else {
            if (right - left < 2) return;
            dist = (right - left) >> 1;
            seat = left + dist;
        }
        this.live.add(`${left},${right}`);
        this.heapPush([-dist, seat, left, right]);
    }

    less(a, b) {
        for (let i = 0; i < 4; i++) {
            if (a[i] !== b[i]) return a[i] < b[i];
        }
        return false;
    }

    heapPush(item) {
        const h = this.heap;
        h.push(item);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!this.less(h[i], h[parent])) break;
            [h[i], h[parent]] = [h[parent], h[i]];
            i = parent;
        }
    }

    heapPop() {
        const h = this.heap;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let smallest = i;
                if (l < h.length && this.less(h[l], h[smallest])) smallest = l;
                if (r < h.length && this.less(h[r], h[smallest])) smallest = r;
                if (smallest === i) break;
                [h[i], h[smallest]] = [h[smallest], h[i]];
                i = smallest;
            }
        }
        return top;
    }
}
