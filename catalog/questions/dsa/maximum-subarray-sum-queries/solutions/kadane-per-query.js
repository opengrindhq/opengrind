function maxSubarrayQueries(arr, queries) {
    const answers = [];
    for (const [l, r] of queries) {
        let cur = arr[l];
        let best = arr[l];
        for (let i = l + 1; i <= r; i++) {
            cur = Math.max(arr[i], cur + arr[i]);
            best = Math.max(best, cur);
        }
        answers.push(best);
    }
    return answers;
}
