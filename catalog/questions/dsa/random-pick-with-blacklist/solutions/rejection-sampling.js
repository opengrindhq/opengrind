class Solution {
  constructor(n, blacklist, blacklistSize) {
    this.n = n;
    this.blocked = new Set(blacklist);
  }

  pick() {
    // Draw until the value is not blacklisted.
    while (true) {
      const value = Math.floor(Math.random() * this.n);
      if (!this.blocked.has(value)) return value;
    }
  }
}
