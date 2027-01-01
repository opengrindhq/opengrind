/**
 * @param {string} s
 * @return {Node}
 */
function buildTree(s) {
    const stack = [];
    let root = null;
    let count = 0;
    for (const ch of s) {
        if (ch === '(') {
            count++;
            const node = new Node(count, []);
            if (stack.length === 0) {
                root = node;
            } else {
                const parent = stack[stack.length - 1];
                parent.children.push(node);
            }
            stack.push(node);
        } else {
            stack.pop(); // The pair that just closed: its node gets no more children.
        }
    }
    return root;
}
