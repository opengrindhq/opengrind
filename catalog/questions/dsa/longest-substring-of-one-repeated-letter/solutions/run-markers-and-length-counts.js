function longestRepeating(s, queryCharacters, queryIndices) {
  const n = s.length;
  const B = 256;
  const chars = Array.from(s);
  // bnd[j] is 1 when a run starts at j; bnd[n] is an end marker. blk[b] is 1 when block b holds a marker.
  const bnd = new Uint8Array(n + 1);
  bnd[0] = 1;
  bnd[n] = 1;
  for (let j = 1; j < n; j++) {
    if (chars[j] !== chars[j - 1]) bnd[j] = 1;
  }
  const nb = Math.floor(n / B) + 1;
  const blk = new Uint8Array(nb);
  const blockHasMarker = (bb) => {
    const e = Math.min((bb + 1) * B, n + 1);
    for (let t = bb * B; t < e; t++) if (bnd[t]) return 1;
    return 0;
  };
  for (let b = 0; b < nb; b++) blk[b] = blockHasMarker(b);

  const freq = new Int32Array(n + 2);
  let st0 = 0;
  for (let j = 1; j <= n; j++) {
    if (bnd[j]) {
      freq[j - st0]++;
      st0 = j;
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
  for (let L = 1; L <= n; L++) if (freq[L] > 0) push(L);

  const prevMarker = (i) => {
    const b = Math.floor(i / B);
    for (let j = i; j >= b * B; j--) if (bnd[j]) return j;
    for (let bb = b - 1; bb >= 0; bb--) {
      if (blk[bb]) {
        for (let j = Math.min((bb + 1) * B, n + 1) - 1; j >= bb * B; j--) if (bnd[j]) return j;
      }
    }
    return 0;
  };

  const nextMarker = (i) => {
    const j = i + 1;
    const b = Math.floor(j / B);
    const end = Math.min((b + 1) * B, n + 1);
    for (let t = j; t < end; t++) if (bnd[t]) return t;
    for (let bb = b + 1; bb < nb; bb++) {
      if (blk[bb]) {
        const e = Math.min((bb + 1) * B, n + 1);
        for (let t = bb * B; t < e; t++) if (bnd[t]) return t;
      }
    }
    return n;
  };

  const setMarker = (j, v) => {
    bnd[j] = v;
    const bb = Math.floor(j / B);
    blk[bb] = blockHasMarker(bb);
  };

  const runsTouching = (lo, hi) => {
    const res = [];
    let st = prevMarker(lo);
    while (st <= hi) {
      const en = nextMarker(st);
      res.push([st, en]);
      if (en >= n) break;
      st = en;
    }
    return res;
  };

  const answers = [];
  for (let q = 0; q < queryIndices.length; q++) {
    const i = queryIndices[q];
    const ch = queryCharacters[q];
    if (chars[i] !== ch) {
      const lo = i > 0 ? i - 1 : 0;
      const hi = i + 1 < n ? i + 1 : n - 1;
      for (const [a, e] of runsTouching(lo, hi)) freq[e - a]--;
      chars[i] = ch;
      if (i >= 1) setMarker(i, chars[i] !== chars[i - 1] ? 1 : 0);
      if (i + 1 <= n - 1) setMarker(i + 1, chars[i + 1] !== chars[i] ? 1 : 0);
      for (const [a, e] of runsTouching(lo, hi)) {
        const L = e - a;
        if (freq[L] === 0) push(L);
        freq[L]++;
      }
    }
    while (freq[heap[0]] === 0) pop();
    answers.push(heap[0]);
  }
  return answers;
}
