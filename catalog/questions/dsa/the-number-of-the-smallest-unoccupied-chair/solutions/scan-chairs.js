function smallestChair(times, targetFriend) {
  const order = times.map((_, i) => i);
  order.sort((a, b) => times[a][0] - times[b][0]);

  const leavesAt = []; // leavesAt[c] is when the friend now on chair c leaves
  for (const i of order) {
    const arrive = times[i][0];
    const leave = times[i][1];
    let chair = 0;
    while (chair < leavesAt.length && leavesAt[chair] > arrive) chair++;
    if (chair === leavesAt.length) {
      leavesAt.push(leave);
    } else {
      leavesAt[chair] = leave;
    }
    if (i === targetFriend) return chair;
  }
  return -1;
}
