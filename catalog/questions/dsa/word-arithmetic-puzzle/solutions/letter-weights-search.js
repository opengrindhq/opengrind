function isSolvable(words, result) {
  const weight = new Map();
  const leadingLetters = new Set();
  const addWeight = (ch, v) => weight.set(ch, (weight.get(ch) || 0) + v);
  for (const word of words) {
    if (word.length > 1) leadingLetters.add(word[0]);
    let place = 1;
    for (let k = word.length - 1; k >= 0; k--) {
      addWeight(word[k], place);
      place *= 10;
    }
  }
  if (result.length > 1) leadingLetters.add(result[0]);
  let unit = 1;
  for (let k = result.length - 1; k >= 0; k--) {
    addWeight(result[k], -unit);
    unit *= 10;
  }
  const letters = [...weight.keys()].sort(
    (a, b) => Math.abs(weight.get(b)) - Math.abs(weight.get(a)));
  if (letters.length > 10) return false;
  const coef = letters.map((ch) => weight.get(ch));
  const size = coef.map(Math.abs);
  const leading = letters.map((ch) => leadingLetters.has(ch));
  const bound = new Array(letters.length + 1).fill(0);
  for (let i = letters.length - 1; i >= 0; i--) bound[i] = bound[i + 1] + 9 * size[i];
  const used = new Array(10).fill(false);

  function assign(i, total) {
    const reach = bound[i];
    if (i === coef.length) return total === 0;
    if (Math.abs(total) > reach) return false;
    for (let digit = 0; digit < 10; digit++) {
      if (used[digit] || (digit === 0 && leading[i])) continue;
      used[digit] = true;
      const add = coef[i] * digit;
      if (assign(i + 1, total + add)) return true;
      used[digit] = false;
    }
    return false;
  }

  return assign(0, 0);
}
