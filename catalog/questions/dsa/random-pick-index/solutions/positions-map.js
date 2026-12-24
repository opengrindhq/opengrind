class Solution {
  /**
   * @param {number[]} nums
   */
  constructor(nums) {
    this.positions = new Map();
    nums.forEach((value, i) => {
      if (!this.positions.has(value)) this.positions.set(value, []);
      this.positions.get(value).push(i);
    });
  }

  /**
   * @param {number} target
   * @return {number}
   */
  pick(target) {
    const matches = this.positions.get(target);
    const slot = Math.floor(Math.random() * matches.length);
    return matches[slot];
  }
}
