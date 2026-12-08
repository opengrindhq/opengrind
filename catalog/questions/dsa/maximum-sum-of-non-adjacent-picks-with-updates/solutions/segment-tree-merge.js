function bestPicksSumAfterUpdates(nums, queries) {
    const NEG = -1e15;  // stands in for "no such choice"; far below any real sum
    const MOD = 1000000007;
    const n = nums.length;
    let size = 1;
    while (size < n) size *= 2;

    // Per node: A, B, C, D are the best sums for (first picked?, last picked?) = (0,0), (0,1), (1,0), (1,1).
    const A = new Array(2 * size).fill(0);
    const B = new Array(2 * size).fill(NEG);
    const C = new Array(2 * size).fill(NEG);
    const D = new Array(2 * size).fill(0);

    const setLeaf = (node, value) => {
        A[node] = 0;
        B[node] = NEG;
        C[node] = NEG;
        D[node] = value;
    };

    // The two ends meeting at the seam may not both be picked.
    const pull = (node) => {
        const L = 2 * node, R = 2 * node + 1;
        A[node] = Math.max(NEG, A[L] + A[R], A[L] + C[R], B[L] + A[R]);
        B[node] = Math.max(NEG, A[L] + B[R], A[L] + D[R], B[L] + B[R]);
        C[node] = Math.max(NEG, C[L] + A[R], C[L] + C[R], D[L] + A[R]);
        D[node] = Math.max(NEG, C[L] + B[R], C[L] + D[R], D[L] + B[R]);
    };

    // Padding leaves hold 0, which never changes the best sum.
    for (let i = 0; i < size; i++) setLeaf(size + i, i < n ? nums[i] : 0);
    for (let node = size - 1; node >= 1; node--) pull(node);

    let total = 0;
    for (const [pos, value] of queries) {
        let node = size + pos;
        setLeaf(node, value);
        for (node >>= 1; node >= 1; node >>= 1) pull(node);
        const best = Math.max(A[1], B[1], C[1], D[1]);
        total = (total + best) % MOD;
    }
    return total;
}
