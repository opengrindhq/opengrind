/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number[]}
 */
function findThePrefixCommonArray(a, b) {
    const result = [];
    for (let i = 0; i < a.length; i++) {
        const firstA = new Set(a.slice(0, i + 1));
        const firstB = new Set(b.slice(0, i + 1));
        const shared = [...firstA].filter((value) => firstB.has(value));
        result.push(shared.length);
    }
    return result;
}
