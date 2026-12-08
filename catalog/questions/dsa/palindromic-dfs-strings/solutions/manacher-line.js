/**
 * @param {number[]} parent
 * @param {string} s
 * @return {boolean[]}
 */
function findAnswer(parent, s) {
    const n = parent.length;
    const children = Array.from({ length: n }, () => []);
    for (let v = 1; v < n; v++) children[parent[v]].push(v);

    // Pre-order with the last child first, reversed: each node comes after its children, in increasing child order.
    const preorder = [];
    const stack = [0];
    while (stack.length > 0) {
        const v = stack.pop();
        preorder.push(v);
        for (const c of children[v]) stack.push(c);
    }
    const order = preorder.reverse();

    const position = new Array(n);
    order.forEach((v, i) => { position[v] = i; });
    const size = new Array(n).fill(1);
    for (const v of order) {
        if (v !== 0) size[parent[v]] += size[v];
    }

    // Letters with a separator between each, so odd and even palindromes both have a centre.
    const m = 2 * n + 1;
    const text = new Array(m).fill("#");
    for (let i = 0; i < n; i++) text[2 * i + 1] = s[order[i]];
    const radius = new Array(m).fill(0);
    let center = 0, right = 0;
    for (let i = 0; i < m; i++) {
        if (i < right) radius[i] = Math.min(right - i, radius[2 * center - i]);
        while (i - radius[i] - 1 >= 0 && i + radius[i] + 1 < m && text[i - radius[i] - 1] === text[i + radius[i] + 1]) {
            radius[i]++;
        }
        if (i + radius[i] > right) {
            center = i;
            right = i + radius[i];
        }
    }

    const answer = [];
    for (let v = 0; v < n; v++) {
        const r = position[v];
        const left = r - size[v] + 1;
        answer.push(radius[left + r + 1] >= r - left);
    }
    return answer;
}
