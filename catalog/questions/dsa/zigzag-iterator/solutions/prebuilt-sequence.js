class ZigzagIterator {
  constructor(v1, v2) {
    this.items = []; // every value, in the order it comes out
    let i = 0;
    let j = 0;
    let turn = 0;
    while (i < v1.length || j < v2.length) {
      if ((turn === 0 && i < v1.length) || j >= v2.length) {
        this.items.push(v1[i]);
        i++;
      } else {
        this.items.push(v2[j]);
        j++;
      }
      turn = 1 - turn;
    }
    this.pos = 0;
  }

  hasNext() {
    return this.pos < this.items.length;
  }

  next() {
    const value = this.items[this.pos];
    this.pos++;
    return value;
  }
}
