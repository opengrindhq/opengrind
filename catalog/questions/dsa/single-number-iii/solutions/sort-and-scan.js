/**
 * @param {number[]} nums
 * @return {number[]}
 */
function singleNumber(nums) {
    const s = [...nums].sort((a, b) => a - b); // equal values now sit side by side
    const out = [];
    let i = 0;
    while (i < s.length) {
        const value = s[i];
        if (i + 1 < s.length && s[i + 1] === value) {
            i += 2; // a pair: skip both
        } else {
            out.push(value); // the next box differs, or there is none
            i += 1;
        }
    }
    return out;
}
