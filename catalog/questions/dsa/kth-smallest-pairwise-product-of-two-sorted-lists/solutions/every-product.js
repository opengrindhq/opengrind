function kthSmallestProduct(nums1, nums2, k) {
    const products = [];
    for (const x of nums1) {
        for (const y of nums2) {
            products.push(x * y);
        }
    }
    const inOrder = [...products].sort((a, b) => a - b);
    const position = k - 1;  // places are counted from 1, positions from 0
    return inOrder[position];
}
