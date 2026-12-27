/**
 * @param {number[]} arr
 * @return {number[]}
 */
function threeEqualParts(arr) {
    const n = arr.length;

    // The binary number read from arr[lo] up to, but not including, arr[hi], as its digits without the
    // zeros in front. Two such texts are equal exactly when the numbers are.
    const value = (lo, hi) => {
        while (lo < hi && arr[lo] === 0) lo++;
        return arr.slice(lo, hi).join("");
    };

    for (let i = 0; i < n - 2; i++) {
        const first = value(0, i + 1);
        for (let j = i + 2; j < n; j++) {
            const second = value(i + 1, j);
            const third = value(j, n);
            if (first === second && second === third) return [i, j];
        }
    }
    return [-1, -1];
}
