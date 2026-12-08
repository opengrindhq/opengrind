class AutocompleteSystem {
  constructor(sentences, times) {
    this.counts = new Map();
    sentences.forEach((s, i) => this.counts.set(s, times[i]));
    this.typed = "";
  }

  input(c) {
    if (c === "#") {
      this.counts.set(this.typed, (this.counts.get(this.typed) || 0) + 1);
      this.typed = "";
      return [];
    }
    this.typed += c;
    const matches = [...this.counts.keys()].filter((s) => s.startsWith(this.typed));
    matches.sort((a, b) => {
      const byCount = this.counts.get(b) - this.counts.get(a);
      if (byCount !== 0) return byCount;
      return a < b ? -1 : a > b ? 1 : 0;
    });
    return matches.slice(0, 3);
  }
}
