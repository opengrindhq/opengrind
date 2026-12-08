class CombinationIterator {
    constructor(characters, combinationLength) {
        const n = characters.length, k = combinationLength;
        this.combos = [];
        this.pos = 0;
        const picks = [];
        for (let i = 0; i < k; i++) picks.push(i);
        while (true) {
            this.combos.push(picks.map(p => characters[p]).join(""));
            // Find the rightmost pick that can still move one place right.
            let i = k - 1;
            while (i >= 0 && picks[i] === n - k + i) i--;
            if (i < 0) break;
            picks[i]++;
            for (let j = i + 1; j < k; j++) picks[j] = picks[j - 1] + 1;
        }
    }

    next() {
        return this.combos[this.pos++];
    }

    hasNext() {
        return this.pos < this.combos.length;
    }
}
