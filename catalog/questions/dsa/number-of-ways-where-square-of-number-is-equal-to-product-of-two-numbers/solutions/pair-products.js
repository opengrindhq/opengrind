/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function numTriplets(nums1, nums2) {
    const countTriplets = (squared, pairs) => {
        const products = new Map(); // product -> how many pairs of positions give it
        for (let j = 0; j < pairs.length; j++) {
            for (let k = j + 1; k < pairs.length; k++) {
                const product = pairs[j] * pairs[k];
                products.set(product, (products.get(product) || 0) + 1);
            }
        }
        let total = 0;
        for (const x of squared) {
            const square = x * x;
            const ways = products.get(square) || 0;
            total += ways;
        }
        return total;
    };
    return countTriplets(nums1, nums2) + countTriplets(nums2, nums1);
}
