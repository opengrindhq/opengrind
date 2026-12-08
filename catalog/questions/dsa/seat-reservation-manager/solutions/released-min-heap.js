// JavaScript has no built-in heap, so this keeps a small binary min-heap in an array.
class SeatManager {
    /**
     * @param {number} n
     */
    constructor(n) {
        this.nextUntouched = 1;  // the lowest seat nobody has taken yet
        this.givenBack = [];     // min-heap of seats that were taken and then given back
    }

    /**
     * @return {number}
     */
    reserve() {
        if (this.givenBack.length > 0) {
            return this.popMin();
        }
        return this.nextUntouched++;
    }

    /**
     * @param {number} seatNumber
     * @return {void}
     */
    unreserve(seatNumber) {
        this.pushMin(seatNumber);
    }

    pushMin(val) {
        const h = this.givenBack;
        h.push(val);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (h[parent] <= h[i]) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    popMin() {
        const h = this.givenBack;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let smallest = i;
                if (l < h.length && h[l] < h[smallest]) smallest = l;
                if (r < h.length && h[r] < h[smallest]) smallest = r;
                if (smallest === i) break;
                [h[smallest], h[i]] = [h[i], h[smallest]];
                i = smallest;
            }
        }
        return top;
    }
}
