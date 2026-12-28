/**
 * @param {string} expression
 * @return {string}
 */
function smallestParenthesizedSum(expression) {
    const plus = expression.indexOf("+");
    const left = expression.slice(0, plus);
    const right = expression.slice(plus + 1);
    let bestValue = null;
    let bestText = "";
    for (let i = 0; i < left.length; i++) {
        for (let j = 1; j <= right.length; j++) {
            const outerLeft = i > 0 ? Number(left.slice(0, i)) : 1;
            const inner = Number(left.slice(i)) + Number(right.slice(0, j));
            const outerRight = j < right.length ? Number(right.slice(j)) : 1;
            const value = outerLeft * inner * outerRight;
            const placed = left.slice(0, i) + "(" + left.slice(i) + "+" + right.slice(0, j) + ")" + right.slice(j);
            if (bestValue === null || value < bestValue) {
                bestValue = value;
                bestText = placed;
            }
        }
    }
    return bestText;
}
