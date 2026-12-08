/**
 * @param {number[]} candies
 * @param {number} extraCandies
 * @return {boolean[]}
 */
function kidsWithCandies(candies, extraCandies) {
    const most = Math.max(...candies);
    return candies.map((count) => count + extraCandies >= most);
}
