function constructArray(n, k) {
  const ans = [];
  for (let v = 1; v < n - k; v++) {
    ans.push(v);
  }
  let lo = n - k;
  let hi = n;
  let takeLow = true;
  while (lo <= hi) {
    ans.push(takeLow ? lo++ : hi--);
    takeLow = !takeLow;
  }
  return ans;
}
