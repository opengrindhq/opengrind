'use strict';
// The prefix tree the suggestions come from.
//
// Each node stands for one character, and the path from the root to a node spells a prefix. A node
// with a count above 0 ends a word, and the count is how many times that word has been searched.
//
//     const tree = new PrefixTree();
//     tree.put('rain', 12);
//     tree.put('rainbow', 30);
//     tree.wordsUnder('rai');   // [rain 12, rainbow 30], in no particular order

const { Match } = require('./ranking.js');

class Node {
    constructor() {
        this.children = new Map(); // character -> Node
        this.count = 0;
    }
}

class PrefixTree {
    constructor() {
        this._root = new Node();
        this._words = 0;
    }

    /** How many words the tree holds. */
    get size() {
        return this._words;
    }

    /** Stores word with count as its count. */
    put(word, count) {
        let node = this._root;
        for (const letter of word) {
            let child = node.children.get(letter);
            if (child === undefined) {
                child = new Node();
                node.children.set(letter, child);
            }
            node = child;
        }
        if (node.count === 0) this._words += 1;
        node.count = count;
    }

    /** Forgets word and its count. Longer words through the same nodes stay. */
    remove(word) {
        const parent = this._find(word.slice(0, -1));
        const last = word[word.length - 1];
        if (parent === null || !parent.children.has(last) || parent.children.get(last).count === 0) return;
        parent.children.delete(last);
        this._words -= 1;
    }

    /** How many times word has been searched, or 0 for a word the tree doesn't hold. */
    count(word) {
        const node = this._find(word);
        return node === null ? 0 : node.count;
    }

    /** Every word that starts with prefix, with its count, in no particular order. */
    wordsUnder(prefix) {
        const start = this._find(prefix);
        if (start === null) return [];
        const found = [];
        if (start.count > 0) found.push(new Match(prefix, start.count));
        const stack = [[start, prefix]];
        while (stack.length > 0) {
            const [node, text] = stack.pop();
            for (const [letter, child] of node.children) {
                const word = text + letter;
                if (child.count > 0) found.push(new Match(word, child.count));
                stack.push([child, word]);
            }
        }
        return found;
    }

    /** Every word in the tree with its count, for the nightly export. */
    words() {
        return this.wordsUnder('');
    }

    /** Nodes in the tree, the root included. The support console shows it to watch memory. */
    nodes() {
        let total = 0;
        const stack = [this._root];
        while (stack.length > 0) {
            const node = stack.pop();
            total += 1;
            stack.push(...node.children.values());
        }
        return total;
    }

    /** The node prefix leads to, or null when the tree has no such path. */
    _find(prefix) {
        let node = this._root;
        for (const letter of prefix) {
            node = node.children.get(letter);
            if (node === undefined) return null;
        }
        return node;
    }
}

module.exports = { PrefixTree };
