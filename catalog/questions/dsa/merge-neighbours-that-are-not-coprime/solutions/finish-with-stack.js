function mergeNeighbours(nums) {
  const stack = [];
  for (const num of nums) {
    let value = num;
    while (stack.length > 0) {
      const top = stack[stack.length - 1];
      const shared = gcd(top, value);
      if (shared === 1) break;
      value = (top / shared) * value;
      stack.pop();
    }
    stack.push(value);
  }
  return stack;
}

function gcd(a, b) {
  while (b !== 0) {
    [a, b] = [b, a % b];
  }
  return a;
}
