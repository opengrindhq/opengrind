class Solution {
  /**
   * @param {number[]} nums
   */
  constructor(nums) {
    this.nums = nums;
  }

  /**
   * @param {number} target
   * @return {number}
   */
  pick(target) {
    let answer = -1;
    let seen = 0;
    for (let i = 0; i < this.nums.length; i++) {
      const value = this.nums[i];
      if (value === target) {
        seen++;
        // The newest match takes the answer with chance one over the number of matches seen so far.
        const draw = 1 + Math.floor(Math.random() * seen);
        if (draw === 1) answer = i;
      }
    }
    return answer;
  }
}
