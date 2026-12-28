class FrequencyTracker {
    constructor() {
        this.count = new Map();        // number -> how many copies it has
        this.numbersWith = new Map();  // copies -> how many numbers have exactly that many
    }

    bump(table, key, delta) {
        table.set(key, (table.get(key) || 0) + delta);
    }

    add(number) {
        const old = this.count.get(number) || 0;
        const now = old + 1;
        if (old > 0) this.bump(this.numbersWith, old, -1);
        this.count.set(number, now);
        this.bump(this.numbersWith, now, 1);
    }

    deleteOne(number) {
        const old = this.count.get(number);
        if (!old) return;
        const now = old - 1;
        this.bump(this.numbersWith, old, -1);
        if (now > 0) {
            this.count.set(number, now);
            this.bump(this.numbersWith, now, 1);
        } else {
            this.count.delete(number);
        }
    }

    hasFrequency(frequency) {
        return (this.numbersWith.get(frequency) || 0) > 0;
    }
}
