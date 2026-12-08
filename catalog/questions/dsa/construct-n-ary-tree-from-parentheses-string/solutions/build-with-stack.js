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
            if (stack.length === 0) root = node;
            else stack[stack.length - 1].children.push(node);
            stack.push(node);
        } else {
            stack.pop();
        }
    }
    return root;
}
