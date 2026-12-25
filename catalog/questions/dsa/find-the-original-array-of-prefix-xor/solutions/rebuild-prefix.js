/**
 * @param {number[]} pref
 * @return {number[]}
 */
function findArray(pref) {
    const arr = [];
    for (let i = 0; i < pref.length; i++) {
        // XOR every element found so far, then pick the element that turns that value into pref[i].
        let running = 0;
        for (const x of arr) {
            running ^= x;
        }
        const element = pref[i] ^ running;
        arr.push(element);
    }
    return arr;
}
