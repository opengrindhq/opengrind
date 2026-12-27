class RangeFreqQuery {
  /**
   * @param {number[]} arr
   */
  constructor(arr) {
    this.arr = arr;
  }

  /**
   * @param {number} left
   * @param {number} right
   * @param {number} value
   * @return {number}
   */
  query(left, right, value) {
    let count = 0;
    for (let i = left; i <= right; i++) {
      if (this.arr[i] === value) count++;
    }
    return count;
  }
}
