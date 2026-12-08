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
    const list = this.positions.get(target);
    return list[Math.floor(Math.random() * list.length)];
  }
}
