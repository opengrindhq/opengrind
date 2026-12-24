class SmallestInfiniteSet {
  constructor() {
    this.nextFree = 1;      // smallest number never taken out of the infinite set
    this.back = new Set();  // numbers put back and not yet taken out
  }

  popSmallest() {
    if (this.back.size > 0) {
      const num = Math.min(...this.back);
      this.back.delete(num);
      return num;
    }
    const num = this.nextFree;
    this.nextFree += 1;
    return num;
  }

  addBack(num) {
    // Numbers from nextFree up are still in the set, so putting them back does nothing.
    if (num < this.nextFree) {
      this.back.add(num);
    }
  }
}
