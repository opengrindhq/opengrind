function reverseString(s) {
  let left = 0, right = s.length - 1;
  while (left < right) {
    const first = s[left], last = s[right];
    s[left] = last;
    s[right] = first;
    left++;
    right--;
  }
}
