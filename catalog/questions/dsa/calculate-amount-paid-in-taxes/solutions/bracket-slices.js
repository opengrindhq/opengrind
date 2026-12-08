/**
 * @param {number[][]} brackets
 * @param {number} income
 * @return {number}
 */
function calculateTax(brackets, income) {
    let tax = 0;
    let edge = 0;
    for (const [upper, percent] of brackets) {
        if (edge >= income) break;
        // Only the dollars between the previous edge and the income, capped at this bracket's upper edge.
        const taxed = Math.min(income, upper) - edge;
        tax += taxed * percent / 100;
        edge = upper;
    }
    return tax;
}
