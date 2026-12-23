/**
 * @param {number} n
 * @param {number[][]} meetings
 * @return {number}
 */
function mostBooked(n, meetings) {
    const byStart = meetings.slice().sort((a, b) => a[0] - b[0]);
    const freeRooms = new MinHeap((a, b) => a < b);
    for (let r = 0; r < n; r++) freeRooms.push(r);
    // [finish time, room] for rooms in use, earliest finish first.
    const busy = new MinHeap((a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]));
    const count = new Array(n).fill(0);
    for (const [start, end] of byStart) {
        while (busy.size > 0 && busy.peek()[0] <= start) {
            freeRooms.push(busy.pop()[1]);
        }
        const length = end - start;
        let begins, room;
        if (freeRooms.size > 0) {
            begins = start;
            room = freeRooms.pop();
        } else {
            // Every room is busy: the meeting begins when the first one finishes.
            [begins, room] = busy.pop();
        }
        const finish = begins + length;
        busy.push([finish, room]);
        count[room]++;
    }
    let best = 0;
    for (let r = 1; r < n; r++) {
        if (count[r] > count[best]) best = r;
    }
    return best;
}

class MinHeap {
    constructor(less) {
        this.items = [];
        this.less = less;
    }

    get size() {
        return this.items.length;
    }

    peek() {
        return this.items[0];
    }

    push(x) {
        const a = this.items;
        a.push(x);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (!this.less(a[i], a[p])) break;
            [a[i], a[p]] = [a[p], a[i]];
            i = p;
        }
    }

    pop() {
        const a = this.items;
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
            a[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1;
                const r = l + 1;
                let m = i;
                if (l < a.length && this.less(a[l], a[m])) m = l;
                if (r < a.length && this.less(a[r], a[m])) m = r;
                if (m === i) break;
                [a[i], a[m]] = [a[m], a[i]];
                i = m;
            }
        }
        return top;
    }
}
