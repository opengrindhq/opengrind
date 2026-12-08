class Solution {
  constructor(n, blacklist, blacklistSize) {
    this.size = n - blacklistSize;
    this.remap = new Map();
    const blocked = new Set(blacklist);
    // The next free value at or above the new range.
    let candidate = this.size;
    for (const b of blacklist) {
      if (b < this.size) {
        while (blocked.has(candidate)) candidate++;
        this.remap.set(b, candidate++);
      }
    }
  }

  pick() {
    const r = Math.floor(Math.random() * this.size);
    return this.remap.has(r) ? this.remap.get(r) : r;
  }
}
