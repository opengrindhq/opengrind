/**
 * @param {number[]} coefficients
 * @param {number[]} degrees
 * @return {number[][]}
 */
function combineLikeTerms(coefficients, degrees) {
    const totals = new Map();
    for (let i = 0; i < coefficients.length; i++) {
        totals.set(degrees[i], (totals.get(degrees[i]) || 0) + coefficients[i]);
    }
    const result = [];
    const degreesDesc = [...totals.keys()].sort((a, b) => b - a);
    for (const degree of degreesDesc) {
        if (totals.get(degree) !== 0) result.push([totals.get(degree), degree]);
    }
    return result;
}
