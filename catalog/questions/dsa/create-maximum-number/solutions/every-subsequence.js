function maxNumber(nums1, nums2, k) {
  // Calls use once for every way to take `take` digits in order. The pick is empty again at the end.
  const combinations = (digits, take, start, pick, use) => {
    if (pick.length === take) {
      use();
      return;
    }
    for (let at = start; at < digits.length; at++) {
      pick.push(digits[at]);
      combinations(digits, take, at + 1, pick, use);
      pick.pop();
    }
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
  const pick1 = [], pick2 = [];
  for (let take1 = 0; take1 <= Math.min(nums1.length, k); take1++) {
    const take2 = k - take1;
    if (take2 > nums2.length) continue;
    combinations(nums1, take1, 0, pick1, () => {
      combinations(nums2, take2, 0, pick2, () => {
        const candidate = mergeDigits(pick1, pick2);
        if (compareLists(candidate, best) > 0) best = candidate;
      });
    });
  }
  return best;
}
