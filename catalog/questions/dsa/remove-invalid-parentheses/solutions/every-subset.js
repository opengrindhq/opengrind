/**
 * @param {string} s
 * @return {string[]}
 */
function removeInvalidParentheses(s) {
  const spots = [];
  for (let i = 0; i < s.length; i++) {
    if (s[i] === "(" || s[i] === ")") spots.push(i);
  }
  let best = s.length + 1;
  let found = new Set();
  for (let mask = 0; mask < 1 << spots.length; mask++) {
    const drop = new Set();
    for (let j = 0; j < spots.length; j++) {
      if ((mask >> j) & 1) drop.add(spots[j]);
    }
    if (drop.size > best) continue;
    let kept = "";
    for (let i = 0; i < s.length; i++) {
      if (!drop.has(i)) kept += s[i];
    }
    let depth = 0;
    let valid = true;
    for (const c of kept) {
      if (c === "(") {
        depth++;
      } else if (c === ")") {
        depth--;
        if (depth < 0) {
          valid = false;
          break;
        }
      }
    }
    if (!valid || depth !== 0) continue;
    if (drop.size < best) {
      best = drop.size;
      found = new Set();
    }
    found.add(kept);
  }
  return [...found];
}
