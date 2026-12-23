class StreamChecker {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        // A trie over the words read backwards: children[node] maps a letter to the next node.
        this.children = [new Map()];
        this.ends = [false];
        for (const word of words) {
            let node = 0;
            for (let i = word.length - 1; i >= 0; i--) {
                const c = word[i];
                if (!this.children[node].has(c)) {
                    this.children.push(new Map());
                    this.ends.push(false);
                    this.children[node].set(c, this.children.length - 1);
                }
                node = this.children[node].get(c);
            }
            this.ends[node] = true;
        }
        this.stream = [];
    }

    /**
     * @param {character} letter
     * @return {boolean}
     */
    query(letter) {
        this.stream.push(letter);
        let node = 0;
        for (let length = 1; length <= this.stream.length; length++) {
            const start = this.stream.length - length;
            const ch = this.stream[start]; // the newest letter first, then older ones
            const child = this.children[node].get(ch);
            if (child === undefined) return false; // no word ends with these letters, so no longer ending can match
            node = child;
            if (this.ends[node]) return true;
        }
        return false;
    }
}
