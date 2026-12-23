function minGroups(intervals) {
  const sortedIvs = [...intervals].sort((a, b) => a[0] - b[0]);
  const groups = []; // for each group, the end of its latest interval
  for (const [start, end] of sortedIvs) {
    let placed = false;
    for (let i = 0; i < groups.length; i++) {
      const lastEnd = groups[i];
      if (lastEnd < start) {
        groups[i] = end;
        placed = true;
        break;
      }
    }
    if (!placed) {
      groups.push(end); // every group covers start: open a new one
    }
  }
  return groups.length;
}
