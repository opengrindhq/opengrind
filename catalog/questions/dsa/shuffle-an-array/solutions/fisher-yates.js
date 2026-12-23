class Solution {
  constructor(nums) {
    this.original = [...nums];
    this.current = [...nums];
  }

  reset() {
    this.current = [...this.original];
    return [...this.current];
  }

  shuffle() {
    const arr = this.current;
    for (let i = arr.length - 1; i > 0; i--) {
      const free = i + 1; // positions 0 to i hold the values not placed yet
      const j = Math.floor(Math.random() * free);
      [arr[i], arr[j]] = [arr[j], arr[i]];
    }
    return [...arr];
  }
}
