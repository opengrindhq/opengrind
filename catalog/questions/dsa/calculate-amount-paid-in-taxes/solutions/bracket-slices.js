/**
 * @param {number[][]} brackets
 * @param {number} income
 * @return {number}
 */
function calculateTax(brackets, income) {
    let tax = 0;
    let edge = 0; // where the bracket before this one ended
    for (let i = 0; i < brackets.length; i++) {
        if (edge >= income) break;
        const [upper, percent] = brackets[i];
        const taxed = Math.min(income, upper) - edge; // the dollars that fall inside this bracket
        const owed = taxed * percent / 100;
        tax += owed;
        edge = upper;
    }
    return tax;
}
