/**
 * @param {number[]} grades
 * @return {number}
 */
function maximumGroups(grades) {
  const students = grades.length;
  let groups = 0;
  // The k-th group needs at least k students, so k groups need k(k+1)/2 students in all.
  while (((groups + 1) * (groups + 2)) / 2 <= students) groups++;
  return groups;
}
