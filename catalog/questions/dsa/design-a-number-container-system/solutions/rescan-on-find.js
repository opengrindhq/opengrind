class NumberContainers {
    constructor() {
        this.numberAt = new Map();  // index -> the number it holds now
    }

    change(index, number) {
        this.numberAt.set(index, number);
    }

    find(number) {
        let best = -1;
        for (const [index, held] of this.numberAt) {
            if (held === number && (best === -1 || index < best)) best = index;
        }
        return best;
    }
}
