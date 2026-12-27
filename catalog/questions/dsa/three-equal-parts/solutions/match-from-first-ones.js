/**
 * @param {number[]} arr
 * @return {number[]}
 */
function threeEqualParts(arr) {
    const n = arr.length;
    const ones = [];
    for (let pos = 0; pos < n; pos++) {
        if (arr[pos] === 1) ones.push(pos);
    }
    if (ones.length === 0) return [0, 2];
    if (ones.length % 3 !== 0) return [-1, -1];
    // Equal numbers hold the same number of ones, so we know which ones each part gets.
    const share = ones.length / 3;
    const p1 = ones[0], p2 = ones[share], p3 = ones[2 * share];
    // The last part must run to the end of the list. From its first 1, it is the pattern the others must match.
    const length = n - p3;
    for (let k = 0; k < length; k++) {
        const firstBit = arr[p1 + k], secondBit = arr[p2 + k], lastBit = arr[p3 + k];
        if (firstBit !== lastBit || secondBit !== lastBit) return [-1, -1];
    }
    // Cut right after each copy. The zeros that follow go in front of the next part, where they change nothing.
    const i = p1 + length - 1;
    const j = p2 + length;
    return [i, j];
}
