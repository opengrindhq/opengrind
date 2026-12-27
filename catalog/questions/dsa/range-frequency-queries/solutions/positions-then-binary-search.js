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
    const before = this.countBelow(spots, left);     // positions before the range
    const upTo = this.countBelow(spots, right + 1);  // positions at most right
    return upTo - before;
  }

  // How many positions in spots are below limit.
  countBelow(spots, limit) {
    let lo = 0, hi = spots.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      const spot = spots[mid];
      if (spot < limit) lo = mid + 1;  // spot and every position before it are below limit
      else hi = mid;                   // spot and every position after it are at least limit
    }
    return lo;
  }
}
