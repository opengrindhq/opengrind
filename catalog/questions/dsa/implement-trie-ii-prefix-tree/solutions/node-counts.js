// Each node counts the stored copies that pass through it and the copies that end exactly there.
class Trie {
    constructor() {
        this.root = { pass: 0, end: 0, next: new Map() };
    }

    find(text) {
        let node = this.root;
        for (const ch of text) {
            node = node.next.get(ch);
            if (!node) return null;
        }
        return node;
    }

    /**
     * @param {string} word
     * @return {void}
     */
    insert(word) {
        let node = this.root;
        for (const ch of word) {
            if (!node.next.has(ch)) node.next.set(ch, { pass: 0, end: 0, next: new Map() });
            node = node.next.get(ch);
            node.pass++;
        }
        node.end++;
    }

    /**
     * @param {string} word
     * @return {number}
     */
    countWordsEqualTo(word) {
        const node = this.find(word);
        const ends = node ? node.end : 0;
        return ends;
    }

    /**
     * @param {string} prefix
     * @return {number}
     */
    countWordsStartingWith(prefix) {
        const node = this.find(prefix);
        const passes = node ? node.pass : 0;
        return passes;
    }

    /**
     * @param {string} word
     * @return {void}
     */
    erase(word) {
        let node = this.root;
        for (const ch of word) {
            node = node.next.get(ch);
            node.pass--;
        }
        node.end--;
    }
}
