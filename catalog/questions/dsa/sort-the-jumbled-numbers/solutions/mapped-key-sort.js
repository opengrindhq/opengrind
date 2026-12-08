/**
 * @param {number[]} mapping
 * @param {number[]} nums
 * @return {number[]}
 */
function sortJumbled(mapping, nums) {
    const mappedValue = (x) => {
        let result = 0, place = 1;
        do {
            result += mapping[x % 10] * place;
            place *= 10;
            x = Math.floor(x / 10);
        } while (x > 0);
        return result;
    };
    const keys = nums.map(mappedValue);
    const order = nums.map((_, i) => i);
    // Ties fall back to the input position, so equal keys keep their input order.
    order.sort((a, b) => keys[a] - keys[b] || a - b);
    return order.map((i) => nums[i]);
}
