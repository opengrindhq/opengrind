/**
 * @param {number[]} arr
 * @return {number}
 */
function minSwaps(arr) {
    const n = arr.length;
    // Read the slots left side, node, right side: a search tree's values rise in this order.
    const order = [];
    const stack = [];
    let cur = 0;
    while (cur < n || stack.length > 0) {
        while (cur < n) {
            stack.push(cur);
            cur = 2 * cur + 1;
        }
        const node = stack.pop();
        order.push(node);
        cur = 2 * node + 2;
    }
    const values = [...arr].sort((a, b) => a - b);
    const rank = new Map();
    values.forEach((v, k) => rank.set(v, k));
    // perm[i] is the slot where the value now in slot i belongs.
    const perm = [];
    for (let i = 0; i < n; i++) {
        const place = rank.get(arr[i]);
        const target = order[place];
        perm.push(target);
    }
    const seen = new Array(n).fill(false);
    let cycles = 0;
    for (let start = 0; start < n; start++) {
        if (!seen[start]) {
            cycles++;
            let nxt = start;
            while (!seen[nxt]) {
                const slot = nxt;
                seen[slot] = true;
                nxt = perm[slot];
            }
        }
    }
    // A loop of k slots takes k - 1 swaps, so each loop saves one.
    return n - cycles;
}
