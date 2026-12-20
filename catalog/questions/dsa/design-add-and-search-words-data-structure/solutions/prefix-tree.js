function newNode() {
    // next holds the node after each letter; end says a stored word ends here.
    return { end: false, next: new Array(26).fill(null) };
}

class WordDictionary {
    constructor() {
        this.root = newNode();
    }

    addWord(word) {
        let node = this.root;
        for (const letter of word) {
            const k = letter.charCodeAt(0) - 97;
            if (node.next[k] === null) node.next[k] = newNode();
            node = node.next[k];
        }
        node.end = true;
    }

    search(word) {
        return this.match(this.root, word, 0);
    }

    // node is where the first i letters of the query lead.
    match(node, word, i) {
        if (i === word.length) return node.end; // the query is used up: does a stored word end here?
        const letter = word[i];
        if (letter === ".") {
            for (let key = 0; key < 26; key++) { // a dot tries every letter that comes next
                const child = node.next[key];
                if (child !== null && this.match(child, word, i + 1)) return true;
            }
            return false;
        }
        const child = node.next[letter.charCodeAt(0) - 97];
        return child !== null && this.match(child, word, i + 1);
    }
}
