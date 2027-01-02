function maxOrSum(arr1, arr2) {
    const n = arr1.length;
    // For each length, the largest OR of a run that long, and the two added.
    const best1 = new Array(n + 1).fill(0);
    const best2 = new Array(n + 1).fill(0);
    const score = new Array(n + 1).fill(0);
    for (let start = 0; start < n; start++) {
        let or1 = 0, or2 = 0;
        for (let end = start; end < n; end++) {
            or1 |= arr1[end];  // the OR of arr1 from start to end
            or2 |= arr2[end];
            const length = end - start + 1;
            best1[length] = Math.max(best1[length], or1);
            best2[length] = Math.max(best2[length], or2);
            score[length] = best1[length] + best2[length];
        }
    }
    let answer = 0;
    for (const s of score) answer = Math.max(answer, s);
    return answer;
}
