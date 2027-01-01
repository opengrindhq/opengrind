/**
 * @param {number[]} sessionIds
 * @param {number[]} steps
 * @param {number} flowLength
 * @return {number[]}
 */
function checkoutConversionPermille(sessionIds, steps, flowLength) {
    const reached = new Array(flowLength).fill(0);
    for (let i = 0; i < steps.length; i++) {
        const session = sessionIds[i];
        const step = steps[i];
        let repeat = false;
        for (let earlier = 0; earlier < i; earlier++) {
            if (sessionIds[earlier] === session && steps[earlier] === step) {
                repeat = true;
                break;
            }
        }
        if (!repeat) {
            reached[step]++;
        }
    }
    const rates = [];
    for (let step = 0; step + 1 < flowLength; step++) {
        const here = reached[step];
        const following = reached[step + 1];
        rates.push(here === 0 ? 0 : Math.floor(1000 * following / here));
    }
    return rates;
}
