function maxEvents(events) {
  const used = new Array(events.length).fill(false);
  let lastDay = 0;
  for (const [, end] of events) lastDay = Math.max(lastDay, end);
  let attended = 0;
  for (let day = 1; day <= lastDay; day++) {
    let best = -1;
    for (let i = 0; i < events.length; i++) {
      const [start, end] = events[i];
      if (!used[i] && start <= day && day <= end && (best === -1 || end < events[best][1])) best = i;
    }
    if (best !== -1) {
      used[best] = true;
      attended++;
    }
  }
  return attended;
}
