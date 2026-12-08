function isPalindrome(s, lo, hi) {
  while (lo < hi) {
    if (s[lo++] !== s[hi--]) return false;
  }
  return true;
}

function walk(s, start, current, result) {
  if (start === s.length) {
    result.push(current.slice());
    return;
  }
  for (let end = start + 1; end <= s.length; end++) {
    if (isPalindrome(s, start, end - 1)) {
      current.push(s.slice(start, end));
      walk(s, end, current, result);
      current.pop();
    }
  }
}

function partition(s) {
  const result = [];
  walk(s, 0, [], result);
  return result;
}
