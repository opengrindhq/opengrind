/**
 * @param {number[]} grades
 * @return {number}
 */
function maximumGroups(grades) {
  const order = [...grades].sort((a, b) => a - b);
  const totals = []; // one total for each group built
  let first = 0;
  let size = 1;
  while (first < order.length) {
    const group = order.slice(first, first + size);
    const total = group.reduce((sum, grade) => sum + grade, 0);
    if (group.length === size) {
      totals.push(total);
    } else {
      // Too few students for a bigger group: they join the last one.
      totals[totals.length - 1] += total;
    }
    first += size;
    size++;
  }
  return totals.length;
}
