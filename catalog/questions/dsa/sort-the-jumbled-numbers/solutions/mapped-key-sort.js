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
    const key = nums.map(mapped);
    const indexes = nums.map((_, i) => i);
    // Ties fall back to the input position, so equal new values keep their input order.
    indexes.sort((a, b) => key[a] - key[b] || a - b);
    const ordered = indexes.map((i) => nums[i]);
    return ordered;
}
