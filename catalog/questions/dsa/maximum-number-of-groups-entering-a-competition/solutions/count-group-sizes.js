/**
 * @param {number[]} grades
 * @return {number}
 */
function maximumGroups(grades) {
  const students = grades.length;
  let groups = 0;
  let needed = 1; // the fewest students that groups + 1 groups can use
  while (needed <= students) {
    groups++;
    needed += groups + 1;
  }
  return groups;
}
