/**
 * @param {number[][]} pairs
 * @return {number[][]}
 */
function validArrangement(pairs) {
    const leaving = new Map();
    const balance = new Map();
    for (const [start, end] of pairs) {
        if (!leaving.has(start)) {
            leaving.set(start, []);
        }
        leaving.get(start).push(end);
        balance.set(start, (balance.get(start) || 0) + 1);
        balance.set(end, (balance.get(end) || 0) - 1);
    }
    let first = pairs[0][0];
    for (const [node, b] of balance) {
        if (b === 1) {
            first = node;
            break;
        }
    }

    const stack = [first];
    const route = [];
    while (stack.length > 0) {
        const v = stack[stack.length - 1];
        const outs = leaving.get(v);
        if (outs && outs.length > 0) {
            stack.push(outs.pop());
        } else {
            route.push(stack.pop());
        }
    }
    route.reverse();

    const result = [];
    for (let i = 0; i + 1 < route.length; i++) {
        result.push([route[i], route[i + 1]]);
    }
    return result;
}
