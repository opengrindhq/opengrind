/**
 * @param {number[]} nums
 * @param {number[][]} ops
 * @return {number[]}
 */
function distinctInRanges(nums, ops) {
    const updPos = [];
    const updVal = [];
    const queries = [];
    for (const op of ops) {
        if (op[0] === 1) {
            queries.push([op[1] - 1, op[2] - 1, updPos.length, queries.length]);
        } else {
            updPos.push(op[1] - 1);
            updVal.push(op[2]);
        }
    }
    const arr = nums.slice();
    const block = Math.max(1, Math.round(Math.pow(arr.length, 2 / 3)));
    queries.sort((a, b) => {
        const ba = Math.floor(a[0] / block), bb = Math.floor(b[0] / block);
        if (ba !== bb) return ba - bb;
        const ra = Math.floor(a[1] / block), rb = Math.floor(b[1] / block);
        if (ra !== rb) return ra - rb;
        return a[2] - b[2];
    });
    const freq = new Array(1000001).fill(0);
    let distinct = 0;
    let cl = 0, cr = -1, ct = 0;
    const answers = new Array(queries.length).fill(0);
    for (const [l, r, t, idx] of queries) {
        while (ct !== t) {
            const forward = ct < t;
            const k = forward ? ct : ct - 1;
            const p = updPos[k];
            const v = updVal[k];
            if (cl <= p && p <= cr) {
                freq[arr[p]]--;
                if (freq[arr[p]] === 0) distinct--;
                if (freq[v] === 0) distinct++;
                freq[v]++;
            }
            const old = arr[p];
            arr[p] = v;
            updVal[k] = old;
            ct = forward ? k + 1 : k;
        }
        while (cr < r) {
            cr++;
            const x = arr[cr];
            if (freq[x] === 0) distinct++;
            freq[x]++;
        }
        while (cl > l) {
            cl--;
            const x = arr[cl];
            if (freq[x] === 0) distinct++;
            freq[x]++;
        }
        while (cr > r) {
            const x = arr[cr];
            freq[x]--;
            if (freq[x] === 0) distinct--;
            cr--;
        }
        while (cl < l) {
            const x = arr[cl];
            freq[x]--;
            if (freq[x] === 0) distinct--;
            cl++;
        }
        answers[idx] = distinct;
    }
    return answers;
}
