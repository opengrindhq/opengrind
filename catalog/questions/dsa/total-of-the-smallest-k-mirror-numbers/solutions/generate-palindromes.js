function reverseDigits(x) {
  let r = 0;
  while (x > 0) {
    r = r * 10 + (x % 10);
    x = Math.floor(x / 10);
  }
  return r;
}

// The last digit comes out first.
function digitsBackwards(x, base) {
  const digits = [];
  while (x > 0) {
    digits.push(x % base);
    x = Math.floor(x / base);
  }
  return digits;
}

function kMirror(k, n) {
  let total = 0;
  let found = 0;
  for (let length = 1; ; length++) {
    // A base 10 palindrome is set by its first half; an odd length uses the middle digit once.
    const halfLen = Math.floor((length + 1) / 2);
    const low = 10 ** (halfLen - 1), high = 10 ** halfLen;
    for (let half = low; half < high; half++) {
      const pal = length % 2 === 1
        ? half * 10 ** (halfLen - 1) + reverseDigits(Math.floor(half / 10))
        : half * 10 ** halfLen + reverseDigits(half);
      const backwards = digitsBackwards(pal, k);
      const forwards = [...backwards].reverse();
      if (forwards.join(" ") === backwards.join(" ")) {
        total += pal;
        if (++found === n) return total;
      }
    }
  }
}
