/**
 * @param {number[]} candies
 * @param {number} extraCandies
 * @return {boolean[]}
 */
function kidsWithCandies(candies, extraCandies) {
    let largest = 0;
    for (const count of candies) {
        largest = Math.max(largest, count);
    }

    const result = [];
    for (const count of candies) {
        const total = count + extraCandies;
        result.push(total >= largest);
    }
    return result;
}
