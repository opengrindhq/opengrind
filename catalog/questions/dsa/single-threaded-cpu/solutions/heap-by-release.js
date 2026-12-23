function getOrder(tasks) {
  const n = tasks.length;
  const byRelease = [...Array(n).keys()].sort((a, b) => tasks[a][0] - tasks[b][0]);

  // Binary min-heap of [duration, number]: shortest first, lowest number on a tie.
  const ready = [];
  const less = (a, b) => (a[0] !== b[0] ? a[0] < b[0] : a[1] < b[1]);
  const push = (item) => {
    ready.push(item);
    let i = ready.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (!less(ready[i], ready[parent])) break;
      [ready[i], ready[parent]] = [ready[parent], ready[i]];
      i = parent;
    }
  };
  const pop = () => {
    const top = ready[0];
    const last = ready.pop();
    if (ready.length > 0) {
      ready[0] = last;
      let i = 0;
      for (;;) {
        const left = 2 * i + 1;
        const right = left + 1;
        let best = i;
        if (left < ready.length && less(ready[left], ready[best])) best = left;
        if (right < ready.length && less(ready[right], ready[best])) best = right;
        if (best === i) break;
        [ready[i], ready[best]] = [ready[best], ready[i]];
        i = best;
      }
    }
    return top;
  };

  const result = [];
  let clock = 0;
  let pos = 0;
  while (pos < n || ready.length > 0) {
    // Nobody is waiting: jump to the next release.
    if (ready.length === 0 && tasks[byRelease[pos]][0] > clock) clock = tasks[byRelease[pos]][0];
    while (pos < n && tasks[byRelease[pos]][0] <= clock) {
      const i = byRelease[pos++];
      push([tasks[i][1], i]);
    }
    const [duration, task] = pop();
    result.push(task);
    const start = clock;
    clock = start + duration;
  }
  return result;
}
