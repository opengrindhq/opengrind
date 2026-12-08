function maxEvents(events) {
  const sorted = [...events].sort((a, b) => a[1] - b[1]);
  const nextFree = new Map(); // a taken day points to the day to try next
  const firstFree = (day) => {
    let root = day;
    while (nextFree.has(root)) root = nextFree.get(root);
    while (day !== root) {
      const up = nextFree.get(day);
      nextFree.set(day, root);
      day = up;
    }
    return root;
  };
  let attended = 0;
  for (const [start, end] of sorted) {
    const day = firstFree(start);
    if (day <= end) {
      nextFree.set(day, day + 1);
      attended++;
    }
  }
  return attended;
}
