function maxNumber(nums1, nums2, k) {
  const bestOfLength = (digits, length) => {
    let drop = digits.length - length;
    const stack = [];
    for (const d of digits) {
      while (drop > 0 && stack.length > 0 && stack[stack.length - 1] < d) {
        stack.pop();
        drop--;
      }
      stack.push(d);
    }
    return stack.slice(0, length);
  };

  const compareTails = (a, i, b, j) => {
    while (i < a.length && j < b.length) {
      if (a[i] !== b[j]) return a[i] - b[j];
      i++;
      j++;
    }
    return (a.length - i) - (b.length - j);
  };

  const mergeDigits = (a, b) => {
    const out = [];
    let i = 0, j = 0;
    while (i < a.length || j < b.length) {
      if (compareTails(a, i, b, j) > 0) out.push(a[i++]);
      else out.push(b[j++]);
    }
    return out;
  };

  const compareLists = (x, y) => {
    for (let t = 0; t < Math.min(x.length, y.length); t++) {
      if (x[t] !== y[t]) return x[t] - y[t];
    }
    return x.length - y.length;
  };

  let best = [];
  for (let take1 = Math.max(0, k - nums2.length); take1 <= Math.min(nums1.length, k); take1++) {
    const candidate = mergeDigits(bestOfLength(nums1, take1), bestOfLength(nums2, k - take1));
    if (compareLists(candidate, best) > 0) best = candidate;
  }
  return best;
}
