class DisjointSet {
  constructor(n) {
    this.parent = Array.from({ length: n }, (_, i) => i);
    this.rank = new Array(n).fill(0);
    this.size = new Array(n).fill(1);
  }

  root(x) {
    while (this.parent[x] !== x) {
      this.parent[x] = this.parent[this.parent[x]];
      x = this.parent[x];
    }
    return x;
  }

  unionByRank(u, v) {
    let ru = this.root(u);
    let rv = this.root(v);
    if (ru === rv) return;
    if (this.rank[ru] < this.rank[rv]) [ru, rv] = [rv, ru];
    this.parent[rv] = ru;
    this.size[ru] += this.size[rv];
    if (this.rank[ru] === this.rank[rv]) this.rank[ru]++;
  }

  unionBySize(u, v) {
    let ru = this.root(u);
    let rv = this.root(v);
    if (ru === rv) return;
    if (this.size[ru] < this.size[rv]) [ru, rv] = [rv, ru];
    this.parent[rv] = ru;
    this.size[ru] += this.size[rv];
    if (this.rank[ru] === this.rank[rv]) this.rank[ru]++;
  }

  find(u, v) {
    const ru = this.root(u);
    const rv = this.root(v);
    return ru === rv;
  }
}
