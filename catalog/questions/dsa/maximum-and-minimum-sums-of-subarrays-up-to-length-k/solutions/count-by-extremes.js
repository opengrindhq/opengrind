/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMaxSubarraySum(nums, k) {
    const n = nums.length;
    const K = k - 1;
    // Pairs (x, y) with x, y >= 0 and x + y <= m.
    const tri = (m) => (m >= 0 ? ((m + 1) * (m + 2)) / 2 : 0);
    let total = 0;
    for (const isMax of [true, false]) {
        const L = new Array(n).fill(-1);
        const R = new Array(n).fill(n);
        let st = [];
        for (let i = 0; i < n; i++) {
            while (st.length && (isMax ? nums[st[st.length - 1]] < nums[i] : nums[st[st.length - 1]] > nums[i])) st.pop();
            L[i] = st.length ? st[st.length - 1] : -1;
            st.push(i);
        }
        st = [];
        for (let i = n - 1; i >= 0; i--) {
            while (st.length && (isMax ? nums[st[st.length - 1]] <= nums[i] : nums[st[st.length - 1]] >= nums[i])) st.pop();
            R[i] = st.length ? st[st.length - 1] : n;
            st.push(i);
        }
        for (let i = 0; i < n; i++) {
            const A = i - L[i];
            const B = R[i] - i;
            const cnt = tri(K) - tri(K - A) - tri(K - B) + tri(K - A - B);
            total += nums[i] * cnt;
        }
    }
    return total;
}
