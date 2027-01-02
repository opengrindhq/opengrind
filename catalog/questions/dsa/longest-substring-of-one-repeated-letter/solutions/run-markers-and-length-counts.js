function longestRepeating(s, queryCharacters, queryIndices) {
  const n = s.length;
  const BLOCK = 256;
  const chars = Array.from(s);
  // starts[j] is 1 when a run starts at j; starts[n] is an end marker. blockHasStart[b] is 1 when block b holds a marker.
  const starts = new Uint8Array(n + 1);
  starts[0] = 1;
  starts[n] = 1;
  for (let j = 1; j < n; j++) {
    if (chars[j] !== chars[j - 1]) starts[j] = 1;
  }
  const blocks = Math.floor(n / BLOCK) + 1;
  const blockHasStart = new Uint8Array(blocks);
  const holdsStart = (other) => {
    const e = Math.min((other + 1) * BLOCK, n + 1);
    for (let t = other * BLOCK; t < e; t++) if (starts[t]) return 1;
    return 0;
  };
  for (let b = 0; b < blocks; b++) blockHasStart[b] = holdsStart(b);

  // count[length] is how many runs have that length.
  const count = new Int32Array(n + 2);
  let start = 0;
  for (let j = 1; j <= n; j++) {
    if (starts[j]) {
      count[j - start]++;
      start = j;
    }
  }

  // A max-heap of run lengths; a length can stay in it after its count drops to 0, and is skipped when read.
  const heap = [];
  const push = (v) => {
    heap.push(v);
    let i = heap.length - 1;
    while (i > 0) {
      const p = (i - 1) >> 1;
      if (heap[p] >= heap[i]) break;
      [heap[p], heap[i]] = [heap[i], heap[p]];
      i = p;
    }
  };
  const pop = () => {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length > 0) {
      heap[0] = last;
      let i = 0;
      for (;;) {
        const l = 2 * i + 1, r = l + 1;
        let m = i;
        if (l < heap.length && heap[l] > heap[m]) m = l;
        if (r < heap.length && heap[r] > heap[m]) m = r;
        if (m === i) break;
        [heap[m], heap[i]] = [heap[i], heap[m]];
        i = m;
      }
    }
    return top;
  };
  for (let length = 1; length <= n; length++) if (count[length] > 0) push(length);

  const runStart = (i) => {
    const b = Math.floor(i / BLOCK);
    for (let j = i; j >= b * BLOCK; j--) if (starts[j]) return j;
    for (let other = b - 1; other >= 0; other--) {
      if (blockHasStart[other]) {
        for (let j = Math.min((other + 1) * BLOCK, n + 1) - 1; j >= other * BLOCK; j--) if (starts[j]) return j;
      }
    }
    return 0;
  };

  const runEnd = (i) => {
    const j = i + 1;
    const b = Math.floor(j / BLOCK);
    const end = Math.min((b + 1) * BLOCK, n + 1);
    for (let t = j; t < end; t++) if (starts[t]) return t;
    for (let other = b + 1; other < blocks; other++) {
      if (blockHasStart[other]) {
        const e = Math.min((other + 1) * BLOCK, n + 1);
        for (let t = other * BLOCK; t < e; t++) if (starts[t]) return t;
      }
    }
    return n;
  };

  const setMarker = (j, v) => {
    starts[j] = v;
    const other = Math.floor(j / BLOCK);
    blockHasStart[other] = holdsStart(other);
  };

  const runsTouching = (lo, hi) => {
    const runs = [];
    let start = runStart(lo);
    while (start <= hi) {
      const end = runEnd(start);
      runs.push([start, end]);
      if (end >= n) break;
      start = end;
    }
    return runs;
  };

  const answers = [];
  for (let q = 0; q < queryIndices.length; q++) {
    const i = queryIndices[q];
    const ch = queryCharacters[q];
    if (chars[i] !== ch) {
      const lo = i > 0 ? i - 1 : 0;
      const hi = i + 1 < n ? i + 1 : n - 1;
      const oldRuns = runsTouching(lo, hi);
      for (const [first, end] of oldRuns) count[end - first]--;
      chars[i] = ch;
      if (i >= 1) setMarker(i, chars[i] !== chars[i - 1] ? 1 : 0);
      if (i + 1 <= n - 1) setMarker(i + 1, chars[i + 1] !== chars[i] ? 1 : 0);
      const newRuns = runsTouching(lo, hi);
      for (const [first, end] of newRuns) {
        const length = end - first;
        if (count[length] === 0) push(length);
        count[length]++;
      }
    }
    while (count[heap[0]] === 0) pop();
    const longest = heap[0];
    answers.push(longest);
  }
  return answers;
}
