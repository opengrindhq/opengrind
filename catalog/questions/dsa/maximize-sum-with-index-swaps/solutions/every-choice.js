function maxSum(arr1, arr2) {
    const n = arr1.length;
    const swapped = new Array(n).fill(0);

    // Best score once indices 0 to i - 1 are decided.
    function bestFrom(i) {
        if (i === n) {
            const top = arr1.map((value, k) => (swapped[k] ? arr2[k] : value));
            const bottom = arr2.map((value, k) => (swapped[k] ? arr1[k] : value));
            let gaps = 0;  // inside each index
            let links = 0;  // from each index to the next
            for (let k = 0; k < n; k++) {
                gaps += Math.abs(top[k] - bottom[k]);
                if (k > 0) {
                    links += Math.abs(top[k] - bottom[k - 1]);
                }
            }
            const score = gaps + links;
            return score;
        }
        swapped[i] = 0;
        const ifKept = bestFrom(i + 1);
        swapped[i] = 1;
        const ifSwapped = bestFrom(i + 1);
        return Math.max(ifKept, ifSwapped);
    }

    return bestFrom(0);
}
