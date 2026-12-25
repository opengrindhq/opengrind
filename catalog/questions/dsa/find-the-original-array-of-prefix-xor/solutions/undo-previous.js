/**
 * @param {number[]} pref
 * @return {number[]}
 */
function findArray(pref) {
    const arr = [pref[0]];
    for (let i = 1; i < pref.length; i++) {
        const previous = pref[i - 1];
        const element = pref[i] ^ previous;
        arr.push(element);
    }
    return arr;
}
