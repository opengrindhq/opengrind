function largestSumAfterKNegations(nums, k) {
    const arr = nums.slice().sort((a, b) => a - b);
    let total = 0;
    for (const x of arr) total += x;
    for (let i = 0; i < arr.length; i++) {
        if (arr[i] < 0 && k > 0) {
            arr[i] = -arr[i];
            k--;
            total += 2 * arr[i];
        }
    }
    // Flips still left mean no negative is left. Two flips of one number cancel.
    const odd = k % 2;
    let smallest = arr[0];
    for (const x of arr) smallest = Math.min(smallest, x);
    const answer = total - 2 * smallest * odd;
    return answer;
}
