/**
 * @param {number[]} parent
 * @param {string} s
 * @return {boolean[]}
 */
function findAnswer(parent, s) {
    const n = parent.length;
    const children = Array.from({ length: n }, () => []);
    for (let child = 1; child < n; child++) children[parent[child]].push(child);

    const answer = [];
    for (let start = 0; start < n; start++) {
        const letters = [];
        // A stack of [node, finished]: a node's letter is added after its children, the children in increasing order.
        const stack = [[start, false]];
        while (stack.length > 0) {
            const [node, finished] = stack.pop();
            if (finished) {
                letters.push(s[node]);
            } else {
                stack.push([node, true]);
                for (let k = children[node].length - 1; k >= 0; k--) stack.push([children[node][k], false]);
            }
        }
        const text = letters.join("");
        const backwards = letters.reverse().join("");
        answer.push(text === backwards);
    }
    return answer;
}
