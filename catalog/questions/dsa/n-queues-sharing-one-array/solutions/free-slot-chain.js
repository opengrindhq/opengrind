class NQueues {
    constructor(n, s) {
        this.values = new Array(s).fill(0);
        this.next = new Array(s);
        for (let i = 0; i < s; i++) this.next[i] = i + 1;
        this.next[s - 1] = -1;
        this.head = new Array(n).fill(-1);
        this.tail = new Array(n).fill(-1);
        this.freeSlot = 0;
    }

    enqueue(x, m) {
        if (this.freeSlot === -1) return false;
        const slot = this.freeSlot;
        this.freeSlot = this.next[slot];
        this.values[slot] = x;
        this.next[slot] = -1;
        if (this.tail[m] === -1) this.head[m] = slot;
        else this.next[this.tail[m]] = slot;
        this.tail[m] = slot;
        return true;
    }

    dequeue(m) {
        const slot = this.head[m];
        if (slot === -1) return -1;
        const x = this.values[slot];
        this.head[m] = this.next[slot];
        if (this.head[m] === -1) this.tail[m] = -1;
        this.next[slot] = this.freeSlot;
        this.freeSlot = slot;
        return x;
    }
}
