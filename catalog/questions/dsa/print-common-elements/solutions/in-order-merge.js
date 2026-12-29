function treeInOrder(levels) {
    const n = levels.length;
    if (n === 0 || levels[0] === -1) return [];
    const value = new Array(n).fill(0);
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(-1);
    value[0] = levels[0];
    let count = 1;
    let pos = 1;
    const queue = [0];
    let head = 0;
    while (head < queue.length && pos < n) {
        const parent = queue[head++];
        const leftEntry = levels[pos];
        const rightEntry = pos + 1 < n ? levels[pos + 1] : -1;
        if (leftEntry !== -1) {
            left[parent] = count;
            queue.push(count);
            value[count] = leftEntry;
            count++;
        }
        if (rightEntry !== -1) {
            right[parent] = count;
            queue.push(count);
            value[count] = rightEntry;
            count++;
        }
        pos += 2;
    }
    const out = [];
    const stack = [];
    let node = 0;
    while (stack.length > 0 || node !== -1) {
        while (node !== -1) {
            stack.push(node);
            node = left[node];
        }
        node = stack.pop();
        const current = value[node];
        out.push(current);
        node = right[node];
    }
    return out;
}

function printCommonElements(tree1, tree2) {
    const xs = treeInOrder(tree1);
    const ys = treeInOrder(tree2);
    const common = [];
    let i = 0, j = 0;
    while (i < xs.length && j < ys.length) {
        const a = xs[i], b = ys[j];
        if (a === b) {
            common.push(a);
            i++;
            j++;
        } else if (a < b) {
            i++;
        } else {
            j++;
        }
    }
    return common;
}
