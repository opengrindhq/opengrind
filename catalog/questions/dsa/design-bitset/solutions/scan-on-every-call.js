class Bitset {
  constructor(size) {
    this.bits = new Array(size).fill(0);
  }

  fix(idx) {
    this.bits[idx] = 1;
  }

  unfix(idx) {
    this.bits[idx] = 0;
  }

  flip() {
    this.bits = this.bits.map((bit) => 1 - bit);
  }

  all() {
    return this.count() === this.bits.length;
  }

  one() {
    return this.count() > 0;
  }

  count() {
    let ones = 0;
    for (const bit of this.bits) ones += bit;
    return ones;
  }

  toString() {
    return this.bits.join("");
  }
}
