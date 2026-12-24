class Solution {
  constructor(n, blacklist, blacklistSize) {
    this.size = n - blacklistSize;
    this.standins = new Map();
    const blocked = new Set(blacklist);
    // The next value past the draws that may be free.
    let candidate = this.size;
    for (const b of blacklist) {
      if (b < this.size) {
        while (blocked.has(candidate)) candidate++;
        const free = candidate;
        this.standins.set(b, free);
        candidate = free + 1;
      }
    }
  }

  pick() {
    const r = Math.floor(Math.random() * this.size);
    return this.standins.has(r) ? this.standins.get(r) : r;
  }
}
