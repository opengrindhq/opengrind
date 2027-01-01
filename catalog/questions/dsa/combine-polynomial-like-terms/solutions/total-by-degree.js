/**
 * @param {number[]} coefficients
 * @param {number[]} degrees
 * @return {number[][]}
 */
function combineLikeTerms(coefficients, degrees) {
    const totals = new Map();
    for (let i = 0; i < coefficients.length; i++) {
        const before = totals.get(degrees[i]) || 0;
        const total = before + coefficients[i];
        totals.set(degrees[i], total);
    }
    const order = [...totals.keys()].sort((a, b) => b - a);
    const result = [];
    for (const degree of order) {
        const kept = totals.get(degree);
        if (kept !== 0) result.push([kept, degree]);
    }
    return result;
}
