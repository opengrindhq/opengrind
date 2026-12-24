function reverseStr(s, k) {
  const letters = s.split("");
  const n = letters.length;
  for (let start = 0; start < n; start += 2 * k) {
    // The flipped stretch stops after k letters, or at the string's end if that comes first.
    const end = Math.min(start + k, n);
    let left = start, right = end - 1;
    while (left < right) {
      const first = letters[left], last = letters[right];
      letters[left] = last;
      letters[right] = first;
      left++;
      right--;
    }
  }
  return letters.join("");
}
