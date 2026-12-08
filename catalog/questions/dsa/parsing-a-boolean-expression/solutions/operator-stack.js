/**
 * @param {string} expression
 * @return {boolean}
 */
function parseBoolExpr(expression) {
    if (expression.length === 1) return expression === "t";
    // Each open group keeps its operator and the values finished so far inside it.
    const groups = [];
    for (const ch of expression) {
        if (ch === "&" || ch === "|" || ch === "!") {
            groups.push({ op: ch, values: [] });
        } else if (ch === "t" || ch === "f") {
            groups[groups.length - 1].values.push(ch === "t");
        } else if (ch === ")") {
            const { op, values } = groups.pop();
            let result;
            if (op === "!") result = !values[0];
            else if (op === "&") result = values.every(Boolean);
            else result = values.some(Boolean);
            if (groups.length === 0) return result;
            groups[groups.length - 1].values.push(result);
        }
    }
    return false;
}
