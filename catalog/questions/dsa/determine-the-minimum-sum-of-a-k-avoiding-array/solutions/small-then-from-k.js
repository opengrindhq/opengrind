function runSum(first, last) {
  // The sum of first, first + 1, ..., last. An empty run, where last is first - 1, gives 0.
  const count = last - first + 1;
  return (first + last) * count / 2;
}

function minimumSum(n, k) {
  const half = Math.floor(k / 2);
  // Two different numbers up to half add up to less than k, so none of them clash.
  const small = Math.min(n, half);
  const smallSum = runSum(1, small);
  let total = smallSum;
  const rest = n - small;
  // The rest are k, k + 1, and so on. Any pair that includes one of them adds up to more than k.
  const last = k + rest - 1;
  const restSum = runSum(k, last);
  total += restSum;
  return total;
}
