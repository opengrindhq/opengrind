function jobSequencing(jobs) {
  const n = jobs.length;
  // slots[s] holds the profit of the job in slot s; 0 means the slot is free. Slot 0 stands for "no slot".
  const slots = new Array(n + 1).fill(0);
  let count = 0, total = 0;
  const ordered = [...jobs].sort((x, y) => y[2] - x[2]);
  for (const [, deadline, profit] of ordered) {
    let slot = Math.min(deadline, n);
    while (slot > 0 && slots[slot] > 0) slot--;
    if (slot > 0) {
      slots[slot] = profit;
      count++;
      total += profit;
    }
  }
  return [count, total];
}
