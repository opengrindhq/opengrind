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
    const add = (tree, block) => {
        for (; block <= size; block += block & -block) tree[block]++;
    };
    const countUpto = (tree, block) => {
        let total = 0;
        for (; block > 0; block -= block & -block) total += tree[block];
        return total;
    };

    const arr1 = [nums[0]], arr2 = [nums[1]];
    const tree1 = new Array(size + 1).fill(0);
    const tree2 = new Array(size + 1).fill(0);
    add(tree1, rankOf(nums[0]));
    add(tree2, rankOf(nums[1]));
    for (let i = 2; i < nums.length; i++) {
        const x = nums[i], r = rankOf(x);
        const upto1 = countUpto(tree1, r); // values in arr1 at or below x
        const upto2 = countUpto(tree2, r);
        const big1 = arr1.length - upto1;
        const big2 = arr2.length - upto2;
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
