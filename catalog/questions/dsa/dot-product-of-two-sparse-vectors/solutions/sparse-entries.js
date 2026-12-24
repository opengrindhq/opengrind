class SparseVector {
  constructor(nums) {
    // Only the nonzero entries are kept, as [position, value] pairs.
    this.entries = [];
    for (let i = 0; i < nums.length; i++) {
      const x = nums[i];
      if (x !== 0) this.entries.push([i, x]);
    }
  }

  dotProduct(vec) {
    let total = 0;
    for (const [i, x] of this.entries) {
      const other = vec[i]; // the entry at the same position
      const product = x * other;
      total += product;
    }
    return total;
  }
}
