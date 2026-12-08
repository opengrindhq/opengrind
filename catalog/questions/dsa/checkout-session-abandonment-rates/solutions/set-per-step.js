/**
 * @param {number[]} sessionIds
 * @param {number[]} steps
 * @param {number} flowLength
 * @return {number[]}
 */
function checkoutConversionPermille(sessionIds, steps, flowLength) {
    const seen = Array.from({ length: flowLength }, () => new Set());
    for (let i = 0; i < steps.length; i++) {
        seen[steps[i]].add(sessionIds[i]);
    }
    const counts = seen.map(s => s.size);
    const result = [];
    for (let i = 0; i + 1 < flowLength; i++) {
        result.push(counts[i] === 0 ? 0 : Math.floor(1000 * counts[i + 1] / counts[i]));
    }
    return result;
}
