function average(salary) {
  const ordered = [...salary].sort((a, b) => a - b); // a sorted copy: the lowest is first, the highest is last
  const middle = ordered.slice(1, -1);
  let rest = 0;
  for (const value of middle) {
    rest += value;
  }
  const count = middle.length;
  const answer = rest / count;
  return answer;
}
