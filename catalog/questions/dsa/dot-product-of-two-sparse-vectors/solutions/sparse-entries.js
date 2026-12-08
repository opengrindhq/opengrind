class SparseVector {
  constructor(nums) {
    // Only the nonzero entries are kept, as [position, value] pairs.
    this.entries = [];
    nums.forEach((x, i) => {
      if (x !== 0) this.entries.push([i, x]);
    });
  }

  dotProduct(vec) {
    let total = 0;
    for (const [i, x] of this.entries) total += x * vec[i];
    return total;
  }
}
