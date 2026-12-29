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
        const value = op === "&" ? left[0] & right[0] : left[0] | right[0];
        // The operator can end up as & or as |. One of the two is a change.
        const andChange = op === "&" ? 0 : 1;
        const orChange = 1 - andChange;
        // An & is 0 with one side at 0, and 1 with both at 1. An | is the other way round.
        const and0 = Math.min(left[1], right[1]) + andChange;
        const and1 = left[2] + right[2] + andChange;
        const or0 = left[1] + right[1] + orChange;
        const or1 = Math.min(left[2], right[2]) + orChange;
        const joined = [value, Math.min(and0, or0), Math.min(and1, or1)];
        parts.push(joined);
    };
    for (const ch of expression) {
        if (ch === "(") {
            ops.push(ch);
        } else if (ch === "0" || ch === "1") {
            // A 1 needs one change to be 0 and none to be 1. A 0 is the other way round.
            const digit = Number(ch);
            parts.push([digit, digit, 1 - digit]);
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
