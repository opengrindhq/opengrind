/**
 * @param {number} k
 * @param {number} n
 * @return {number[][]}
 */
function combinationSum3(k, n) {
    const result = [];
    const chosen = [];
    const extend = (start, remaining) => {
        if (chosen.length === k) {
            if (remaining === 0) result.push(chosen.slice());
            return;
        }
        for (let digit = start; digit <= 9 && digit <= remaining; digit++) {
            chosen.push(digit);
            extend(digit + 1, remaining - digit);
            chosen.pop();
        }
    };
    extend(1, n);
    return result;
}
