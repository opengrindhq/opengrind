/**
 * @param {string} s
 * @return {number}
 */
function calculate(s) {
  const nums = []; // numbers waiting for an operator, the newest last
  const ops = []; // operators and open brackets still waiting, the newest last
  const rank = (op) => (op === '+' || op === '-' ? 1 : 2);
  const applyOp = (op) => {
    const b = nums.pop();
    const a = nums.pop();
    let value;
    if (op === '+') value = a + b;
    else if (op === '-') value = a - b;
    else if (op === '*') value = a * b;
    else value = Math.trunc(a / b);
    nums.push(value);
  };
  const n = s.length;
  let i = 0;
  while (i < n) {
    const c = s[i];
    if (c >= '0' && c <= '9') {
      let v = 0;
      while (i < n && s[i] >= '0' && s[i] <= '9') {
        v = v * 10 + (s.charCodeAt(i) - 48);
        i++;
      }
      nums.push(v);
      continue;
    }
    if (c === '(') {
      ops.push(c);
    } else if (c === ')') {
      while (ops[ops.length - 1] !== '(') applyOp(ops.pop());
      ops.pop();
    } else {
      while (ops.length && ops[ops.length - 1] !== '(' && rank(ops[ops.length - 1]) >= rank(c)) {
        applyOp(ops.pop());
      }
      ops.push(c);
    }
    i++;
  }
  while (ops.length) applyOp(ops.pop());
  return nums.pop();
}
