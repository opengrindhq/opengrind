/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number[][]} queries
 * @return {number[]}
 */
function handleQuery(nums1, nums2, queries) {
    const n = nums1.length;
    // ones[node]: how many 1s the node's stretch holds. flip[node]: its children still owe it a flip.
    const ones = new Array(4 * n).fill(0);
    const flip = new Array(4 * n).fill(false);

    function build(node, lo, hi) {
        if (lo === hi) {
            ones[node] = nums1[lo];
            return;
        }
        const mid = Math.floor((lo + hi) / 2);
        build(2 * node, lo, mid);
        build(2 * node + 1, mid + 1, hi);
        ones[node] = ones[2 * node] + ones[2 * node + 1];
    }

    function flipNode(node, start, end) {
        const size = end - start + 1;
        const held = ones[node];
        flip[node] = !flip[node];
        const now = size - held;
        ones[node] = now;
    }

    function update(node, lo, hi, left, right) {
        if (right < lo || hi < left) return;
        if (left <= lo && hi <= right) {
            flipNode(node, lo, hi);
            return;
        }
        const mid = Math.floor((lo + hi) / 2);
        if (flip[node]) {
            flipNode(2 * node, lo, mid);
            flipNode(2 * node + 1, mid + 1, hi);
            flip[node] = false;
        }
        update(2 * node, lo, mid, left, right);
        update(2 * node + 1, mid + 1, hi, left, right);
        const fromLeft = ones[2 * node];
        const fromRight = ones[2 * node + 1];
        const now = fromLeft + fromRight;
        ones[node] = now;
    }

    build(1, 0, n - 1);
    let total = nums2.reduce((sum, x) => sum + x, 0);
    const answers = [];
    for (const [kind, a, b] of queries) {
        if (kind === 1) {
            update(1, 0, n - 1, a, b);
        } else if (kind === 2) {
            const growth = a * ones[1];
            total += growth;
        } else {
            answers.push(total);
        }
    }
    return answers;
}
