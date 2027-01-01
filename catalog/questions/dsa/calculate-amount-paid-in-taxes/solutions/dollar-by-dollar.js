/**
 * @param {number[][]} brackets
 * @param {number} income
 * @return {number}
 */
function calculateTax(brackets, income) {
    let cents = 0; // one dollar at p percent owes p cents
    for (let dollar = 1; dollar <= income; dollar++) {
        // The first bracket that reaches this dollar is the one that taxes it.
        for (let i = 0; i < brackets.length; i++) {
            const [upper, percent] = brackets[i];
            if (dollar <= upper) {
                cents += percent;
                break;
            }
        }
    }
    return cents / 100;
}
