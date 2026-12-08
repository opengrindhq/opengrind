class RangeFreqQuery {
  /**
   * @param {number[]} arr
   */
  constructor(arr) {
    this.positions = new Map();  // value -> its positions, in increasing order
    for (let i = 0; i < arr.length; i++) {
      if (!this.positions.has(arr[i])) this.positions.set(arr[i], []);
      this.positions.get(arr[i]).push(i);
    }
  }

  /**
   * @param {number} left
   * @param {number} right
   * @param {number} value
   * @return {number}
   */
  query(left, right, value) {
    const spots = this.positions.get(value) || [];
    return this.countBelow(spots, right + 1) - this.countBelow(spots, left);
  }

  // The number of entries in spots that are below limit.
  countBelow(spots, limit) {
    let lo = 0, hi = spots.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      if (spots[mid] < limit) lo = mid + 1;
      else hi = mid;
    }
    return lo;
  }
}
