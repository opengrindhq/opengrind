class TopMovies {
  constructor(k) {
    this.k = k;
    this.counts = new Map(); // movie -> its number of ratings
  }

  rate(movie) {
    this.counts.set(movie, (this.counts.get(movie) || 0) + 1);
  }

  top() {
    const ranked = [...this.counts.keys()];
    // Highest count first, then the smaller name.
    ranked.sort((a, b) => {
      const countA = this.counts.get(a);
      const countB = this.counts.get(b);
      if (countA !== countB) return countB - countA;
      return a < b ? -1 : 1;
    });
    return ranked.slice(0, this.k);
  }
}
