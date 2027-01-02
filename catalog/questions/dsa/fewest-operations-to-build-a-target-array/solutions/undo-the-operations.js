function minOperations(nums) {
  let left = [...nums];
  let adds = 0, doublings = 0;
  while (left.some((x) => x > 0)) {
    // A doubling leaves every entry even, so an odd entry was added to since. Undo that add.
    const odd = left.map((x) => x & 1);
    for (const one of odd) adds += one;
    const even = left.map((x, i) => x - odd[i]);
    left = even;
    if (even.some((x) => x > 0)) {
      // Every entry is even, so undo one doubling of the whole array.
      left = even.map((x) => x / 2);
      doublings++;
    }
  }
  return adds + doublings;
}
