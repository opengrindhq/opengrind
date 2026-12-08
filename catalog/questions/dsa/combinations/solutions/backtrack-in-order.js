function walk(n, k, start, current, result) {
  if (current.length === k) {
    result.push(current.slice());
    return;
  }
  for (let value = start; value <= n - (k - current.length) + 1; value++) {
    current.push(value);
    walk(n, k, value + 1, current, result);
    current.pop();
  }
}

function combine(n, k) {
  const result = [];
  walk(n, k, 1, [], result);
  return result;
}
