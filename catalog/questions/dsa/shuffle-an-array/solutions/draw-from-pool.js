class Solution {
  constructor(nums) {
    this.original = [...nums];
  }

  reset() {
    return [...this.original];
  }

  shuffle() {
    const pool = [...this.original];
    const result = [];
    while (pool.length > 0) {
      const pick = Math.floor(Math.random() * pool.length);
      const value = pool.splice(pick, 1)[0];
      result.push(value);
    }
    return result;
  }
}
