/**
 * @param {number[]} groups
 * @param {number[]} elements
 * @return {number[]}
 */
function assignElements(groups, elements) {
    // out[i]: -1 until an element fits group i
    const out = new Array(groups.length).fill(-1);
    for (let i = 0; i < groups.length; i++) {
        for (let j = 0; j < elements.length; j++) {
            const rest = groups[i] % elements[j];
            if (rest === 0) {
                out[i] = j;
                break;
            }
        }
    }
    return out;
}
