/**
 * @param {number[]} parent
 * @param {string} s
 * @return {boolean[]}
 */
function findAnswer(parent, s) {
    const n = parent.length;
    const children = Array.from({ length: n }, () => []);
    for (let child = 1; child < n; child++) children[parent[child]].push(child);

    // Each node before its children, the last child first. Read backwards, that is every node after
    // its children, in increasing child order.
    const preorder = [];
    const stack = [0];
    while (stack.length > 0) {
        const top = stack.pop();
        preorder.push(top);
        for (const child of children[top]) stack.push(child);
    }
    const order = preorder.reverse();
    const line = order.map((v) => s[v]);

    // Every node's string is the block of `line` that ends at the node.
    const size = new Array(n).fill(1);
    const first = new Array(n).fill(0);
    const last = new Array(n).fill(0);
    for (let end = 0; end < n; end++) {
        const node = order[end];
        const start = end - size[node] + 1;
        first[node] = start;
        last[node] = end;
        if (node !== 0) size[parent[node]] += size[node];
    }

    // A separator on each side of every letter, so odd and even blocks both have a middle.
    const text = ["#"];
    for (const letter of line) text.push(letter, "#");
    const m = text.length;

    // radius[i]: how many steps out from i the two sides still match.
    const radius = new Array(m).fill(0);
    // The palindrome found so far that ends furthest right.
    let left = 0, right = 0;
    for (let i = 0; i < m; i++) {
        let known = 0;
        if (i < right) {
            const mirror = left + right - i;
            known = Math.min(right - i, radius[mirror]);
        }
        let low = i - known - 1, high = i + known + 1;
        while (low >= 0 && high < m && text[low] === text[high]) {
            low--;
            high++;
        }
        radius[i] = high - i - 1;
        if (high - 1 > right) {
            left = low + 1;
            right = high - 1;
        }
    }

    const answer = [];
    for (let x = 0; x < n; x++) {
        const middle = first[x] + last[x] + 1;
        // Steps from the middle of the block to its last letter.
        const need = last[x] - first[x];
        answer.push(radius[middle] >= need);
    }
    return answer;
}
