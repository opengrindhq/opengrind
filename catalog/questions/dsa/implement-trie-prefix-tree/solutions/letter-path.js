// Each node keeps a Map from letter to the next node, and a flag for a stored word ending there.
class Trie {
    constructor() {
        this.root = { next: new Map(), end: false };
    }

    walk(text) {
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
            if (!node.next.has(ch)) node.next.set(ch, { next: new Map(), end: false });
            node = node.next.get(ch);
        }
        node.end = true;
    }

    /**
     * @param {string} word
     * @return {boolean}
     */
    search(word) {
        const node = this.walk(word);
        return node !== null && node.end;
    }

    /**
     * @param {string} prefix
     * @return {boolean}
     */
    startsWith(prefix) {
        const node = this.walk(prefix);
        return node !== null;
    }
}
