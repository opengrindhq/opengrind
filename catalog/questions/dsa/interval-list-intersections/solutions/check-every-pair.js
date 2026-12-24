function intervalIntersection(firstList, secondList) {
  const result = [];
  for (const first of firstList) {
    for (const second of secondList) {
      const start = Math.max(first[0], second[0]);  // the later start
      const end = Math.min(first[1], second[1]);  // the earlier end
      if (start <= end) result.push([start, end]);
    }
  }
  return result;
}
