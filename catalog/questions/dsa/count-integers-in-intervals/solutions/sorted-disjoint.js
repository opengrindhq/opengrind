class CountIntervals {
  constructor() {
    // Piece i runs from starts[i] to ends[i]. Pieces are sorted, and no two share an integer.
    this.starts = [];
    this.ends = [];
    this.total = 0; // how many integers the pieces hold
  }

  add(left, right) {
    const { starts, ends } = this;
    const first = firstAtLeast(ends, left); // first piece that ends at left or later
    const stop = firstAbove(starts, right); // first piece that starts after right
    let gained;
    if (first === stop) {
      gained = right - left + 1;
      starts.splice(first, 0, left);
      ends.splice(first, 0, right);
    } else {
      const last = stop - 1;
      const lo = Math.min(left, starts[first]);
      const hi = Math.max(right, ends[last]);
      let removed = 0;
      for (let i = first; i < stop; i++) removed += ends[i] - starts[i] + 1;
      const joined = hi - lo + 1;
      gained = joined - removed;
      starts.splice(first, stop - first, lo);
      ends.splice(first, stop - first, hi);
    }
    this.total += gained;
  }

  count() {
    return this.total;
  }
}

// Smallest index whose value is at least x.
function firstAtLeast(arr, x) {
  let lo = 0, hi = arr.length;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    if (arr[mid] < x) lo = mid + 1;
    else hi = mid;
  }
  return lo;
}

// Smallest index whose value is greater than x.
function firstAbove(arr, x) {
  let lo = 0, hi = arr.length;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    if (arr[mid] <= x) lo = mid + 1;
    else hi = mid;
  }
  return lo;
}
