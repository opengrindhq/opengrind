function resultArray(nums) {
    // Each value is swapped for its position among the distinct values, so a Fenwick tree can index it.
    const vals = [...new Set(nums)].sort((a, b) => a - b);
    const size = vals.length;
    const rankOf = (x) => {
        let lo = 0, hi = size - 1;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (vals[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo + 1;
    };
    const add = (tree, i) => {
        for (; i <= size; i += i & -i) tree[i]++;
    };
    const countUpto = (tree, i) => {
        let total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    };

    const arr1 = [nums[0]], arr2 = [nums[1]];
    const tree1 = new Array(size + 1).fill(0);
    const tree2 = new Array(size + 1).fill(0);
    add(tree1, rankOf(nums[0]));
    add(tree2, rankOf(nums[1]));
    for (let i = 2; i < nums.length; i++) {
        const x = nums[i], r = rankOf(x);
        const big1 = arr1.length - countUpto(tree1, r);
        const big2 = arr2.length - countUpto(tree2, r);
        if (big1 > big2 || (big1 === big2 && arr1.length <= arr2.length)) {
            arr1.push(x);
            add(tree1, r);
        } else {
            arr2.push(x);
            add(tree2, r);
        }
    }
    return arr1.concat(arr2);
}
