/**
 * @param {string} s
 * @return {Node}
 */
function buildTree(s) {
    const nodeAt = new Map(); // Each node, by the position of its opening bracket.
    let root = null;
    for (let i = 0; i < s.length; i++) {
        if (s[i] !== '(') continue;
        const node = new Node(nodeAt.size + 1, []);
        nodeAt.set(i, node);
        // Look back, past every pair that has closed, for the nearest bracket still open.
        let closed = 0;
        let j = i - 1;
        while (j >= 0) {
            if (s[j] === ')') closed++;
            else if (closed > 0) closed--;
            else break;
            j--;
        }
        if (j < 0) {
            root = node;
        } else {
            const parent = nodeAt.get(j);
            parent.children.push(node);
        }
    }
    return root;
}
