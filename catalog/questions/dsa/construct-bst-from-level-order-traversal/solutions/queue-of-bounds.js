function constructBstInorder(levelOrder) {
    const n = levelOrder.length;
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(-1);
    // A slot is a place where a node may go: [parent, side (0 left, 1 right), low, high]. Its range leaves out both ends.
    const slots = [[-1, 0, -Infinity, Infinity]];
    let head = 0;
    let root = -1;
    for (let i = 0; i < n; i++) {
        const v = levelOrder[i];
        let s;
        do {
            s = slots[head++];
        } while (!(s[2] < v && v < s[3]));
        const [parent, side, low, high] = s;
        if (parent === -1) root = i;
        else if (side === 0) left[parent] = i;
        else right[parent] = i;
        slots.push([i, 0, low, v]);
        slots.push([i, 1, v, high]);
    }
    const out = [];
    const stack = [];
    let cur = root;
    while (stack.length > 0 || cur !== -1) {
        while (cur !== -1) {
            stack.push(cur);
            cur = left[cur];
        }
        cur = stack.pop();
        out.push(levelOrder[cur]);
        cur = right[cur];
    }
    return out;
}
