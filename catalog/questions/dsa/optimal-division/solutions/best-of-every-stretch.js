/**
 * @param {number[]} nums
 * @return {string}
 */
function optimalDivision(nums) {
    const n = nums.length;
    // For the numbers from i to j: the largest and smallest value brackets can give, and how to write each.
    const grid = (fill) => Array.from({ length: n }, () => new Array(n).fill(fill));
    const largest = grid(0);
    const smallest = grid(0);
    const largestText = grid('');
    const smallestText = grid('');
    for (let k = 0; k < n; k++) {
        largest[k][k] = smallest[k][k] = nums[k];
        largestText[k][k] = smallestText[k][k] = String(nums[k]);
    }

    for (let length = 2; length <= n; length++) {
        for (let i = 0; i + length <= n; i++) {
            const j = i + length - 1;
            let high = -1;
            let low = Infinity;
            let highCut = i;
            let lowCut = i;
            // tried[cut] is the largest value when the last division comes right after position cut.
            const tried = new Array(n).fill(null);
            // The last division: the numbers from i to cut, divided by the numbers from cut + 1 to j.
            for (let cut = i; cut < j; cut++) {
                tried[cut] = largest[i][cut] / smallest[cut + 1][j];
                const small = smallest[i][cut] / largest[cut + 1][j];
                if (tried[cut] > high) {
                    high = tried[cut];
                    highCut = cut;
                }
                if (small < low) {
                    low = small;
                    lowCut = cut;
                }
            }
            largest[i][j] = high;
            smallest[i][j] = low;
            largestText[i][j] = largestText[i][highCut] + '/' + wrap(smallestText[highCut + 1][j]);
            smallestText[i][j] = smallestText[i][lowCut] + '/' + wrap(largestText[lowCut + 1][j]);
        }
    }
    return largestText[0][n - 1];
}

// A second part needs brackets only when it holds a division of its own.
function wrap(text) {
    return text.includes('/') ? '(' + text + ')' : text;
}
