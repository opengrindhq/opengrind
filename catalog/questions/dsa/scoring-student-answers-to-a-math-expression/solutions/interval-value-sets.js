function scoreOfStudents(s, answers) {
  const nums = [];
  const ops = [];
  for (let p = 0; p < s.length; p++) {
    if (p % 2 === 0) nums.push(Number(s[p]));
    else ops.push(s[p]);
  }
  const n = nums.length;
  // reach[i][j]: every value the numbers i through j can make under some grouping.
  const reach = Array.from({ length: n }, () => new Array(n));
  for (let i = 0; i < n; i++) reach[i][i] = new Set([nums[i]]);
  for (let length = 2; length <= n; length++) {
    for (let i = 0; i + length - 1 < n; i++) {
      const j = i + length - 1;
      const values = new Set();
      for (let m = i; m < j; m++) {
        // The operator after number m runs last, so each side is already one value.
        const op = ops[m];
        const left = reach[i][m];
        const right = reach[m + 1][j];
        for (const a of left)
          for (const b of right)
            values.add(op === "+" ? a + b : a * b);
      }
      reach[i][j] = values;
    }
  }
  // The correct value: finish each product, then add it to the total.
  let total = 0;
  let term = nums[0];
  for (let k = 0; k + 1 < n; k++) {
    const digit = nums[k + 1];
    if (ops[k] === "*") term *= digit;
    else {
      total += term;
      term = digit;
    }
  }
  const correct = total + term;
  const anyOrder = reach[0][n - 1];
  let score = 0;
  for (const answer of answers) {
    let points = 0;
    if (answer === correct) points = 5;
    else if (anyOrder.has(answer)) points = 2;
    score += points;
  }
  return score;
}
