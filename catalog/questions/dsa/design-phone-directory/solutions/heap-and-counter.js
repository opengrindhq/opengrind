// JavaScript has no built-in heap, so this keeps a small binary min-heap of released numbers in an array.
class PhoneDirectory {
    /**
     * @param {number} maxNumbers
     */
    constructor(maxNumbers) {
        this.taken = new Array(maxNumbers).fill(false);
        this.fresh = 0;   // numbers from here up have never been handed out
        this.freed = [];  // min-heap of released numbers; all of them are below fresh
    }

    pushFreed(x) {
        const h = this.freed;
        h.push(x);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (h[parent] <= h[i]) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    popFreed() {
        const h = this.freed;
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

    /**
     * @return {number}
     */
    get() {
        let number;
        if (this.freed.length > 0) {
            number = this.popFreed();
        } else if (this.fresh < this.taken.length) {
            number = this.fresh++;
        } else {
            return -1;
        }
        this.taken[number] = true;
        return number;
    }

    /**
     * @param {number} number
     * @return {boolean}
     */
    check(number) {
        return !this.taken[number];
    }

    /**
     * @param {number} number
     * @return {void}
     */
    release(number) {
        if (this.taken[number]) {
            this.taken[number] = false;
            this.pushFreed(number);
        }
    }
}
