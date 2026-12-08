class Bitset {
  constructor(size) {
    this.size = size;
    this.bits = new Array(size).fill(0);  // a real bit is the stored bit xor inverted
    this.inverted = 0;                    // 1 when every real bit is currently flipped
    this.ones = 0;                        // how many real bits are 1
  }

  assign(idx, value) {
    if ((this.bits[idx] ^ this.inverted) !== value) {
      this.bits[idx] = value ^ this.inverted;
      this.ones += value === 1 ? 1 : -1;
    }
  }

  fix(idx) {
    this.assign(idx, 1);
  }

  unfix(idx) {
    this.assign(idx, 0);
  }

  flip() {
    this.inverted ^= 1;
    this.ones = this.size - this.ones;
  }

  all() {
    return this.ones === this.size;
  }

  one() {
    return this.ones > 0;
  }

  count() {
    return this.ones;
  }

  toString() {
    return this.bits.map((bit) => bit ^ this.inverted).join("");
  }
}
