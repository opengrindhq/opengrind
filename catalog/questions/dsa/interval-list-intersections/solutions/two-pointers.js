function intervalIntersection(firstList, secondList) {
  const result = [];
  let i = 0, j = 0;
  while (i < firstList.length && j < secondList.length) {
    const first = firstList[i], second = secondList[j];
    const start = Math.max(first[0], second[0]);  // the later start
    const end = Math.min(first[1], second[1]);  // the earlier end
    if (start <= end) result.push([start, end]);
    // The range that ends first cannot meet any later range from the other list.
    if (first[1] < second[1]) i++;
    else j++;
  }
  return result;
}
