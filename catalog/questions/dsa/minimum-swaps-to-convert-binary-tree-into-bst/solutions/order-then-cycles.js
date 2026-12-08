/**
 * @param {number[]} arr
 * @return {number}
 */
function minSwaps(arr) {
    const n = arr.length;
    const order = [];
    const stack = [];
    let cur = 0;
    while (cur < n || stack.length > 0) {
        while (cur < n) {
            stack.push(cur);
            cur = 2 * cur + 1;
        }
        cur = stack.pop();
        order.push(cur);
        cur = 2 * cur + 2;
    }
    const sorted = [...arr].sort((a, b) => a - b);
    const rank = new Map();
    sorted.forEach((v, k) => rank.set(v, k));
    const perm = arr.map(v => order[rank.get(v)]);
    const seen = new Array(n).fill(false);
    let cycles = 0;
    for (let i = 0; i < n; i++) {
        if (!seen[i]) {
            cycles++;
            let j = i;
            while (!seen[j]) {
                seen[j] = true;
                j = perm[j];
            }
        }
    }
    return n - cycles;
}
