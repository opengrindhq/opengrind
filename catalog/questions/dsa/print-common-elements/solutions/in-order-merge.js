function inOrder(levels) {
    const n = levels.length;
    if (n === 0 || levels[0] === -1) return [];
    const val = new Array(n).fill(0);
    const lft = new Array(n).fill(-1);
    const rgt = new Array(n).fill(-1);
    val[0] = levels[0];
    let count = 1;
    let pos = 1;
    const queue = [0];
    let head = 0;
    while (head < queue.length && pos < n) {
        const node = queue[head++];
        for (let side = 0; side < 2 && pos < n; side++, pos++) {
            if (levels[pos] === -1) continue;
            val[count] = levels[pos];
            if (side === 0) lft[node] = count; else rgt[node] = count;
            queue.push(count);
            count++;
        }
    }
    const out = [];
    const stack = [];
    let node = 0;
    while (stack.length > 0 || node !== -1) {
        while (node !== -1) {
            stack.push(node);
            node = lft[node];
        }
        node = stack.pop();
        out.push(val[node]);
        node = rgt[node];
    }
    return out;
}

function printCommonElements(tree1, tree2) {
    const xs = inOrder(tree1);
    const ys = inOrder(tree2);
    const common = [];
    let i = 0, j = 0;
    while (i < xs.length && j < ys.length) {
        if (xs[i] === ys[j]) {
            common.push(xs[i]);
            i++;
            j++;
        } else if (xs[i] < ys[j]) {
            i++;
        } else {
            j++;
        }
    }
    return common;
}
