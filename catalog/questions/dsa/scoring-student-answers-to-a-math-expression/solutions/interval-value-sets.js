function scoreOfStudents(s, answers) {
  const n = Math.floor(s.length / 2) + 1;
  const nums = [];
  const ops = [];
  for (let i = 0; i < s.length; i++) {
    if (i % 2 === 0) nums.push(Number(s[i]));
    else ops.push(s[i]);
  }
  const reach = Array.from({ length: n }, () => new Array(n));
  for (let i = 0; i < n; i++) reach[i][i] = new Set([nums[i]]);
  for (let len = 2; len <= n; len++) {
    for (let i = 0; i + len - 1 < n; i++) {
      const j = i + len - 1;
      const values = new Set();
      for (let m = i; m < j; m++)
        for (const a of reach[i][m])
          for (const b of reach[m + 1][j])
            values.add(ops[m] === "+" ? a + b : a * b);
      reach[i][j] = values;
    }
  }
  let total = 0;
  let term = nums[0];
  for (let m = 0; m + 1 < n; m++) {
    if (ops[m] === "*") term *= nums[m + 1];
    else {
      total += term;
      term = nums[m + 1];
    }
  }
  const correct = total + term;
  const anyOrder = reach[0][n - 1];
  let score = 0;
  for (const a of answers) {
    if (a === correct) score += 5;
    else if (anyOrder.has(a)) score += 2;
  }
  return score;
}
