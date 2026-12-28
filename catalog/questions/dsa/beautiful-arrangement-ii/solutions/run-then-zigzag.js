function constructArray(n, k) {
  const ans = [];
  // The numbers below the block climb in order. Their gaps are all 1, which the block gives anyway.
  for (let v = 1; v < n - k; v++) {
    ans.push(v);
  }
  // The last k + 1 numbers alternate between the lowest and highest left, so their gaps are k down to 1.
  let lo = n - k;
  let hi = n;
  let remaining = k + 1;
  let takeLow = true;
  while (remaining > 0) {
    if (takeLow) {
      ans.push(lo);
      lo++;
    } else {
      ans.push(hi);
      hi--;
    }
    remaining--;
    takeLow = !takeLow;
  }
  return ans;
}
