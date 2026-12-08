function mergeNeighbours(nums) {
  const stack = [];
  for (let value of nums) {
    while (stack.length > 0 && gcd(stack[stack.length - 1], value) > 1) {
      const top = stack.pop();
      value = (top / gcd(top, value)) * value;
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
