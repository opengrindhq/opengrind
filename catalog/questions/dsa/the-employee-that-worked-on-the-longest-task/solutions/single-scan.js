function hardestWorker(n, logs) {
  let previous = 0;
  let bestLength = -1;
  let bestId = -1;
  for (const [employee, finish] of logs) {
    const length = finish - previous;
    previous = finish;
    if (length > bestLength || (length === bestLength && employee < bestId)) {
      bestLength = length;
      bestId = employee;
    }
  }
  return bestId;
}
