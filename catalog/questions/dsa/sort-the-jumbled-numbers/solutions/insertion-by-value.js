/**
 * @param {number[]} mapping
 * @param {number[]} nums
 * @return {number[]}
 */
function sortJumbled(mapping, nums) {
    const mapped = (x) => {
        let value = 0, place = 1;
        do {
            value += mapping[x % 10] * place;
            place *= 10;
            x = Math.floor(x / 10);
        } while (x > 0);
        return value;
    };
    const out = [];
    for (const x of nums) {
        const value = mapped(x);
        let k = out.length;
        // Move left past every earlier number with a larger new value; equal new values stay put.
        while (k > 0 && mapped(out[k - 1]) > value) k--;
        out.splice(k, 0, x);
    }
    return out;
}
