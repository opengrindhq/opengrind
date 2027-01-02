function maxSum(arr1, arr2) {
    // best[c]: the best score so far when the last index is kept (c = 0) or swapped (c = 1).
    const n = arr1.length;
    const first = Math.abs(arr1[0] - arr2[0]);
    let best = [first, first];
    for (let i = 1; i < n; i++) {
        const [kept, swapped] = best;
        const bottomKept = arr2[i - 1];
        const bottomSwapped = arr1[i - 1];
        const gap = Math.abs(arr1[i] - arr2[i]);
        const nextBest = [0, 0];
        for (let choice = 0; choice < 2; choice++) {
            const top = choice === 0 ? arr1[i] : arr2[i];
            const linkKept = Math.abs(top - bottomKept);
            const linkSwapped = Math.abs(top - bottomSwapped);
            const fromKept = kept + linkKept;
            const fromSwapped = swapped + linkSwapped;
            const total = Math.max(fromKept, fromSwapped) + gap;
            nextBest[choice] = total;
        }
        best = nextBest;
    }
    const result = Math.max(best[0], best[1]);
    return result;
}
