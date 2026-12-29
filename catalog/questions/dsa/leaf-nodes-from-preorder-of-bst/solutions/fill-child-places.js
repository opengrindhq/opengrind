function leafNodes(preorder) {
    const leaves = [];
    const waiting = []; // nodes with a free child place, newest last
    const lefts = []; // the left entry of each waiting node, once it is read
    for (const entry of preorder) {
        if (waiting.length > 0) {
            const parent = waiting[waiting.length - 1];
            if (lefts.length < waiting.length) {
                lefts.push(entry); // the newest node's left place was free
            } else {
                const left = lefts.pop(); // entry fills the right place, so parent is done
                waiting.pop();
                if (left === -1 && entry === -1) {
                    leaves.push(parent);
                }
            }
        }
        if (entry !== -1) {
            waiting.push(entry); // a node waits for its own two children
        }
    }
    return leaves;
}
