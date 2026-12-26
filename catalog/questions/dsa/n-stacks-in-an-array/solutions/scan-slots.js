class NStacks {
    constructor(n, s) {
        // Each entry is null when free, or [value, stack, push order].
        this.slots = new Array(s).fill(null);
        this.order = 0;
    }

    push(x, m) {
        for (let i = 0; i < this.slots.length; i++) {
            if (this.slots[i] === null) {
                this.slots[i] = [x, m, this.order];
                this.order++;
                return true;
            }
        }
        return false;
    }

    pop(m) {
        let best = -1;
        let bestOrder = -1;
        for (let i = 0; i < this.slots.length; i++) {
            const slot = this.slots[i];
            if (slot !== null && slot[1] === m && slot[2] > bestOrder) {
                best = i;
                bestOrder = slot[2];
            }
        }
        if (best === -1) return -1;
        const value = this.slots[best][0];
        this.slots[best] = null;
        return value;
    }
}
