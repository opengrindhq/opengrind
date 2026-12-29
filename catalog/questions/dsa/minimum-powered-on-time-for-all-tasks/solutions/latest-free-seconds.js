function findMinimumTime(tasks) {
  const byEnd = [...tasks].sort((a, b) => a[1] - b[1]);
  const lastSecond = byEnd[byEnd.length - 1][1];
  // on[t] is true when the computer is on during second t.
  const on = new Array(lastSecond + 1).fill(false);
  let total = 0;
  for (const [start, end, duration] of byEnd) {
    let running = 0;
    for (let t = start; t <= end; t++) {
      if (on[t]) running++;
    }
    const need = Math.max(0, duration - running);
    // Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
    let added = 0;
    for (let t = end; added < need; t--) {
      if (!on[t]) {
        on[t] = true;
        added++;
      }
    }
    total += added;
  }
  return total;
}
