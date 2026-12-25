class CombinationIterator {
    constructor(characters, combinationLength) {
        this.characters = characters;
        this.k = combinationLength;
        this.last = "";
    }

    // The smallest combination after the last one returned, found by checking every subset.
    following() {
        const n = this.characters.length;
        let best = null;
        for (let mask = 0; mask < 1 << n; mask++) {
            let s = "";
            for (let i = 0; i < n; i++) if (mask >> i & 1) s += this.characters[i];
            if (s.length !== this.k) continue;
            if (s > this.last && (best === null || s < best)) best = s;
        }
        return best;
    }

    next() {
        this.last = this.following();
        return this.last;
    }

    hasNext() {
        return this.following() !== null;
    }
}
