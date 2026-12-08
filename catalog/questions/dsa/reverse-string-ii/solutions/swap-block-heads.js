function reverseStr(s, k) {
  const letters = s.split("");
  for (let start = 0; start < letters.length; start += 2 * k) {
    let left = start;
    // A block with fewer than k letters left ends at the string's end, so all of them flip.
    let right = Math.min(start + k, letters.length) - 1;
    while (left < right) {
      [letters[left], letters[right]] = [letters[right], letters[left]];
      left++;
      right--;
    }
  }
  return letters.join("");
}
