/**
 * @param {number[]} arr
 * @return {number[]}
 */
function arrayRankTransform(arr) {
    const result = [];
    for (const value of arr) {
        const below = new Set();  // the distinct values smaller than this one
        for (const other of arr) {
            if (other < value) below.add(other);
        }
        const rank = 1 + below.size;
        result.push(rank);
    }
    return result;
}
