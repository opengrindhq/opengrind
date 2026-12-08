class NStacks {
    constructor(n, s) {
        this.values = new Array(s).fill(0);
        this.next = new Array(s);
        for (let i = 0; i < s; i++) this.next[i] = i + 1 < s ? i + 1 : -1;
        this.top = new Array(n).fill(-1);
        this.freeHead = 0;
    }

    push(x, m) {
        if (this.freeHead === -1) return false;
        const slot = this.freeHead;
        this.freeHead = this.next[slot];
        this.values[slot] = x;
        this.next[slot] = this.top[m];
        this.top[m] = slot;
        return true;
    }

    pop(m) {
        const slot = this.top[m];
        if (slot === -1) return -1;
        this.top[m] = this.next[slot];
        this.next[slot] = this.freeHead;
        this.freeHead = slot;
        return this.values[slot];
    }
}
