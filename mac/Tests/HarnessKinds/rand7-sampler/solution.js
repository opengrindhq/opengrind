class Sampler {
    constructor() {}

    inRange(count) {
        for (let i = 0; i < count; i++) {
            const r = rand7();
            if (!(r >= 1 && r <= 7)) return false;
        }
        return true;
    }

    distinct(count) {
        const seen = new Set();
        for (let i = 0; i < count; i++) seen.add(rand7());
        return seen.size;
    }
}
