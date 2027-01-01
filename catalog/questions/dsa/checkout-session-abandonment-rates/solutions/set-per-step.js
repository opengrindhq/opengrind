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
    for (let step = 0; step + 1 < flowLength; step++) {
        const here = seen[step].size;
        const following = seen[step + 1].size;
        rates.push(here === 0 ? 0 : Math.floor(1000 * following / here));
    }
    return rates;
}
