function totalPrice(num, k, x) {
  let total = 0;
  for (let position = x; 2 ** (position - 1) <= num; position += x) {
    const half = 2 ** (position - 1);
    const full = Math.floor((num + 1) / (2 * half));
    const rest = (num + 1) % (2 * half);
    total += full * half + Math.max(0, rest - half);
    if (total > k) return total;
  }
  return total;
}

function findMaximumNumber(k, x) {
  let low = 0;
  let high = 2 ** 53;
  while (low < high) {
    const mid = low + Math.floor((high - low + 1) / 2);
    if (totalPrice(mid, k, x) <= k) {
      low = mid;
    } else {
      high = mid - 1;
    }
  }
  return low;
}
