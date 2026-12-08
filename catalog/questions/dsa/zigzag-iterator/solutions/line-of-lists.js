class ZigzagIterator {
  constructor(v1, v2) {
    this.src = [v1, v2];
    this.line = [];
    this.head = 0;
    for (let w = 0; w < 2; w++) {
      if (this.src[w].length > 0) this.line.push([w, 0]);
    }
  }

  hasNext() {
    return this.head < this.line.length;
  }

  next() {
    const [w, pos] = this.line[this.head++];
    if (pos + 1 < this.src[w].length) this.line.push([w, pos + 1]);
    return this.src[w][pos];
  }
}
