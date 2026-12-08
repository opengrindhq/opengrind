function newNode() {
    return { end: false, next: new Array(26).fill(null) };
}

class WordDictionary {
    constructor() {
        this.root = newNode();
    }

    addWord(word) {
        let node = this.root;
        for (const c of word) {
            const k = c.charCodeAt(0) - 97;
            if (node.next[k] === null) node.next[k] = newNode();
            node = node.next[k];
        }
        node.end = true;
    }

    search(word) {
        return this.matchFrom(this.root, word, 0);
    }

    matchFrom(node, word, i) {
        if (i === word.length) return node.end;
        const c = word[i];
        if (c === ".") {
            return node.next.some((child) => child !== null && this.matchFrom(child, word, i + 1));
        }
        const child = node.next[c.charCodeAt(0) - 97];
        return child !== null && this.matchFrom(child, word, i + 1);
    }
}
