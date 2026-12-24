function walk(n, k, start, current, result) {
  if (current.length === k) {
    result.push(current.slice());
    return;
  }
  const needed = k - current.length;
  // Past this value too few numbers remain to fill the choice.
  const last = n - needed + 1;
  for (let value = start; value <= last; value++) {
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
