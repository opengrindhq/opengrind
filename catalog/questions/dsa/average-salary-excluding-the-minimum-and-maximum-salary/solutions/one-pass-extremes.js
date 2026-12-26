function average(salary) {
  let total = 0;
  let lowest = salary[0];
  let highest = salary[0];
  for (const value of salary) {
    total += value;
    lowest = Math.min(lowest, value);
    highest = Math.max(highest, value);
  }
  const rest = total - lowest - highest;
  const count = salary.length - 2; // how many salaries are left
  const answer = rest / count;
  return answer;
}
