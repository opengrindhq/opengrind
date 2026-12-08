function findMinimumTime(tasks) {
  const sorted = [...tasks].sort((a, b) => a[1] - b[1]);
  const on = new Array(2002).fill(false);
  let total = 0;
  for (const [start, end, duration] of sorted) {
    let running = 0;
    for (let t = start; t <= end; t++) {
      if (on[t]) running++;
    }
    let need = duration - running;
    // Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
    for (let t = end; need > 0; t--) {
      if (!on[t]) {
        on[t] = true;
        total++;
        need--;
      }
    }
  }
  return total;
}
