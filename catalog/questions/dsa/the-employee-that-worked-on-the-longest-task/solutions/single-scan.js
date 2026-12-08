function hardestWorker(n, logs) {
  let previous = 0;
  let bestLength = -1;
  let bestId = -1;
  for (const [employee, leaveTime] of logs) {
    const length = leaveTime - previous;
    previous = leaveTime;
    if (length > bestLength || (length === bestLength && employee < bestId)) {
      bestLength = length;
      bestId = employee;
    }
  }
  return bestId;
}
