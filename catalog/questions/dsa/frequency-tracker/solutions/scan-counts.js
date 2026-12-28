class FrequencyTracker {
    constructor() {
        this.count = new Map();  // number -> how many copies it has
    }

    add(number) {
        this.count.set(number, (this.count.get(number) || 0) + 1);
    }

    deleteOne(number) {
        const copies = this.count.get(number) || 0;
        if (copies > 0) this.count.set(number, copies - 1);
    }

    hasFrequency(frequency) {
        for (const copies of this.count.values()) {
            if (copies === frequency) return true;
        }
        return false;
    }
}
