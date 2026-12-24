// Turns the digits into their next larger arrangement. False when there is none.
function stepUp(digits) {
  const last = digits.length - 1;
  let tail = last;  // everything from tail on never rises: its largest order
  let i = tail - 1;
  while (i >= 0 && digits[i] >= digits[tail]) {
    tail = i;
    i--;
  }
  if (i < 0) return false;
  // The tail never rises, so the first larger digit from the right is the smallest larger one.
  let j = last;
  while (digits[j] <= digits[i]) j--;
  [digits[i], digits[j]] = [digits[j], digits[i]];
  for (let lo = tail, hi = last; lo < hi; lo++, hi--) {
    [digits[lo], digits[hi]] = [digits[hi], digits[lo]];
  }
  return true;
}

function nextGreaterElement(n) {
  const limit = 2147483647;
  const number = String(n).split('');
  if (!stepUp(number)) return -1;
  const result = Number(number.join(''));
  return result <= limit ? result : -1;
}
