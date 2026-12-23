function getOrder(tasks) {
  const pending = new Set(tasks.keys());
  const result = [];
  let clock = 0;
  while (pending.size > 0) {
    const ready = [];
    let nextRelease = Infinity;
    for (const i of pending) {
      if (tasks[i][0] <= clock) ready.push(i);
      nextRelease = Math.min(nextRelease, tasks[i][0]);
    }
    if (ready.length === 0) {
      // Nobody is waiting: jump to the next release.
      clock = nextRelease;
      continue;
    }
    // A set keeps its order, so ready runs from the lowest number up and a tie keeps the earlier one.
    let best = ready[0];
    for (const i of ready) {
      if (tasks[i][1] < tasks[best][1]) best = i;
    }
    pending.delete(best);
    result.push(best);
    clock += tasks[best][1];
  }
  return result;
}
