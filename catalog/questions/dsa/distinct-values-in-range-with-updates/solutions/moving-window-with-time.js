/**
 * @param {number[]} nums
 * @param {number[][]} ops
 * @return {number[]}
 */
function distinctInRanges(nums, ops) {
    const updPos = [];
    const updVal = [];
    const queries = [];
    const block = Math.max(1, Math.round(Math.pow(nums.length, 2 / 3)));
    const blockOf = (position) => Math.floor((position - 1) / block);
    let largest = 0;
    for (const value of nums) largest = Math.max(largest, value);
    for (const op of ops) {
        if (op[0] === 1) {
            const i = op[1], j = op[2];
            queries.push([blockOf(i), blockOf(j), updPos.length, i, j, queries.length]);
        } else {
            updPos.push(op[1]);
            updVal.push(op[2]);
            largest = Math.max(largest, op[2]);
        }
    }
    const arr = [0].concat(nums); // positions start at 1, so slot 0 is unused
    // by block of l, then block of r, then updates before
    queries.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2]);
    const freq = new Array(largest + 1).fill(0);
    let distinct = 0;
    const answers = new Array(queries.length).fill(0);
    let left = 1, right = 0, done = 0;
    for (const [, , t, l, r, idx] of queries) {
        while (done !== t) {
            const forward = done < t;
            const k = forward ? done : done - 1;
            const p = updPos[k];
            const newVal = updVal[k];
            const old = arr[p];
            arr[p] = newVal;
            updVal[k] = old;
            if (left <= p && p <= right) {
                if (freq[old] === 1) distinct--;
                freq[old]--;
                if (freq[newVal] === 0) distinct++;
                freq[newVal]++;
            }
            done = forward ? k + 1 : k;
        }
        while (right < r) {
            const x = arr[right + 1];
            if (freq[x] === 0) distinct++;
            freq[x]++;
            right++;
        }
        while (left > l) {
            const x = arr[left - 1];
            if (freq[x] === 0) distinct++;
            freq[x]++;
            left--;
        }
        while (right > r) {
            const x = arr[right];
            if (freq[x] === 1) distinct--;
            freq[x]--;
            right--;
        }
        while (left < l) {
            const x = arr[left];
            if (freq[x] === 1) distinct--;
            freq[x]--;
            left++;
        }
        answers[idx] = distinct;
    }
    return answers;
}
