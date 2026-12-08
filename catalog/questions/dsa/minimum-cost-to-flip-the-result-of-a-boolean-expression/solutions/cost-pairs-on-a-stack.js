/**
 * @param {string} expression
 * @return {number}
 */
function minOperationsToFlip(expression) {
    // Each finished part: [value, cost to make it 0, cost to make it 1].
    const parts = [];
    const ops = [];
    const combine = () => {
        const right = parts.pop();
        const left = parts.pop();
        const op = ops.pop();
        if (op === "&") {
            parts.push([
                left[0] & right[0],
                Math.min(left[1], right[1], left[1] + right[1] + 1),
                Math.min(left[2] + right[2], Math.min(left[2], right[2]) + 1),
            ]);
        } else {
            parts.push([
                left[0] | right[0],
                Math.min(left[1] + right[1], Math.min(left[1], right[1]) + 1),
                Math.min(left[2], right[2], left[2] + right[2] + 1),
            ]);
        }
    };
    for (const ch of expression) {
        if (ch === "(") {
            ops.push(ch);
        } else if (ch === "0") {
            parts.push([0, 0, 1]);
        } else if (ch === "1") {
            parts.push([1, 1, 0]);
        } else if (ch === "&" || ch === "|") {
            while (ops.length > 0 && (ops[ops.length - 1] === "&" || ops[ops.length - 1] === "|")) combine();
            ops.push(ch);
        } else {
            while (ops[ops.length - 1] !== "(") combine();
            ops.pop();
        }
    }
    while (ops.length > 0) combine();
    const [value, cost0, cost1] = parts[0];
    return value === 1 ? cost0 : cost1;
}
