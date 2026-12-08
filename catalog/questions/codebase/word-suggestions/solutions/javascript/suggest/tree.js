'use strict';
// The prefix tree the suggestions come from.
//
// Each node stands for one character, and the path from the root to a node spells a prefix. A node
// with a count above 0 ends a word, and the count is how many times that word has been searched.
//
// Every node also keeps its best words: the first MAX_SUGGESTIONS words under it in the box's order.
// A suggestion reads them and nothing else. A count that changes updates the best words of the nodes
// on its word's path only.
//
//     const tree = new PrefixTree();
//     tree.add('rain', 12);
//     tree.add('rainbow', 30);
//     tree.best('rai', 5);       // ['rainbow', 'rain']

const { MAX_SUGGESTIONS, Match, compare } = require('./ranking.js');

class Node {
    constructor() {
        this.children = new Map(); // character -> Node
        this.count = 0;
        this.top = []; // the best words under this node, itself included, best first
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

    /** Stores word with count as its count. A count of 0 takes the word out. */
    put(word, count) {
        const path = [this._root];
        let node = this._root;
        for (const letter of word) {
            let child = node.children.get(letter);
            if (child === undefined) {
                if (count === 0) return;
                child = new Node();
                node.children.set(letter, child);
            }
            node = child;
            path.push(node);
        }
        const old = node.count;
        if (old === count) return;
        if (old === 0) this._words += 1;
        else if (count === 0) this._words -= 1;
        node.count = count;
        const newKey = new Match(word, count);
        for (let depth = word.length; depth >= 0; depth--) {
            const at = path[depth];
            if (count > old) {
                if (!raise(at.top, newKey)) break;
            } else if (indexOf(at.top, word) >= 0) {
                at.top = bestOf(at, word.slice(0, depth));
            } else {
                break; // not among this node's best, so not among any node's above it
            }
        }
    }

    /** Adds count to word's count; a new word starts with count. */
    add(word, count) {
        this.put(word, this.count(word) + count);
    }

    /** Forgets word and its count. Longer words through the same nodes stay. */
    remove(word) {
        this.put(word, 0);
    }

    /** How many times word has been searched, or 0 for a word the tree doesn't hold. */
    count(word) {
        const node = this._find(word);
        return node === null ? 0 : node.count;
    }

    /** The first k words that start with prefix, in the box's order. k is at most MAX_SUGGESTIONS. */
    best(prefix, k) {
        const node = this._find(prefix);
        if (node === null) return [];
        return node.top.slice(0, k).map((match) => match.word);
    }

    /** Every word that starts with prefix, with its count, in no particular order. */
    wordsUnder(prefix) {
        const start = this._find(prefix);
        if (start === null) return [];
        const found = [];
        const stack = [[start, prefix]];
        while (stack.length > 0) {
            const [node, text] = stack.pop();
            if (node.count > 0) found.push(new Match(text, node.count));
            for (const [letter, child] of node.children) stack.push([child, text + letter]);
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

/** Moves a word whose count went up within one node's best words. False when it isn't among them. */
function raise(top, newKey) {
    const at = indexOf(top, newKey.word);
    if (at >= 0) {
        top.splice(at, 1);
    } else if (top.length === MAX_SUGGESTIONS && compare(newKey, top[top.length - 1]) >= 0) {
        return false;
    }
    let low = 0;
    let high = top.length;
    while (low < high) {
        const middle = (low + high) >> 1;
        if (compare(top[middle], newKey) < 0) low = middle + 1;
        else high = middle;
    }
    top.splice(low, 0, newKey);
    if (top.length > MAX_SUGGESTIONS) top.pop();
    return true;
}

/** A node's best words worked out again from its own word and its children's best words. */
function bestOf(node, text) {
    const keys = node.count > 0 ? [new Match(text, node.count)] : [];
    for (const child of node.children.values()) keys.push(...child.top);
    keys.sort(compare);
    return keys.slice(0, MAX_SUGGESTIONS);
}

function indexOf(top, word) {
    return top.findIndex((match) => match.word === word);
}

module.exports = { PrefixTree };
