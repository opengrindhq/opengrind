function ternaryTree(expression) {
    const pending = []; // Finished subtrees that still wait for their condition, the newest last.
    const n = expression.length;
    for (let i = n - 1; i >= 0; i--) {
        const c = expression[i];
        if (c === "?" || c === ":") continue;
        const node = { letter: c, left: null, right: null };
        if (i + 1 < n && expression[i + 1] === "?") {
            node.left = pending.pop(); // The true branch was finished last.
            node.right = pending.pop();
        }
        pending.push(node);
    }

    const out = [];
    const queue = [pending[pending.length - 1]];
    let head = 0;
    while (head < queue.length) {
        const node = queue[head];
        head += 1;
        if (node === null) {
            out.push("#");
            continue;
        }
        out.push(node.letter);
        queue.push(node.left);
        queue.push(node.right);
    }
    while (out.length > 0 && out[out.length - 1] === "#") out.pop();
    return out;
}
