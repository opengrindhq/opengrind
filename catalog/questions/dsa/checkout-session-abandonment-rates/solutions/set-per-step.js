/**
 * @param {number[]} sessionIds
 * @param {number[]} steps
 * @param {number} flowLength
 * @return {number[]}
 */
function checkoutConversionPermille(sessionIds, steps, flowLength) {
    const seen = Array.from({ length: flowLength }, () => new Set());
    for (let i = 0; i < steps.length; i++) {
        const session = sessionIds[i];
        const step = steps[i];
        // A set keeps one copy, so a repeat changes nothing.
        seen[step].add(session);
    }
    const rates = [];
    for (let start = 0; start + 1 < flowLength; start++) {
        const here = seen[start].size;
        const following = seen[start + 1].size;
        rates.push(here === 0 ? 0 : Math.floor(1000 * following / here));
    }
    return rates;
}
