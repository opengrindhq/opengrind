class DisjointSet {
  constructor(n) {
    this.label = Array.from({ length: n }, (_, i) => i);
  }

  unionByRank(u, v) {
    const keep = this.label[u];
    const old = this.label[v];
    if (keep === old) return;
    for (let i = 0; i < this.label.length; i++) {
      if (this.label[i] === old) this.label[i] = keep;
    }
  }

  unionBySize(u, v) {
    // Labels have no rank or size to compare, so both unions do the same work.
    const keep = this.label[u];
    const old = this.label[v];
    if (keep === old) return;
    for (let i = 0; i < this.label.length; i++) {
      if (this.label[i] === old) this.label[i] = keep;
    }
  }

  find(u, v) {
    return this.label[u] === this.label[v];
  }
}
