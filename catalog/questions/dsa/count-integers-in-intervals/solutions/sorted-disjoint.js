// Stored intervals, sorted and disjoint: starts[i] .. ends[i].
class CountIntervals {
  constructor() {
    this.starts = [];
    this.ends = [];
    this.total = 0;
  }

  add(left, right) {
    const { starts, ends } = this;
    const first = firstAtLeast(ends, left);
    const last = firstAbove(starts, right);
    if (first === last) {
      starts.splice(first, 0, left);
      ends.splice(first, 0, right);
      this.total += right - left + 1;
      return;
    }
    const lo = Math.min(left, starts[first]);
    const hi = Math.max(right, ends[last - 1]);
    let removed = 0;
    for (let i = first; i < last; i++) removed += ends[i] - starts[i] + 1;
    starts.splice(first, last - first, lo);
    ends.splice(first, last - first, hi);
    this.total += hi - lo + 1 - removed;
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
