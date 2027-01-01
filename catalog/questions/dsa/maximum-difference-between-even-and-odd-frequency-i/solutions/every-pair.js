function maxDifference(s) {
  const counts = new Array(26).fill(0);
  for (const letter of s) counts[letter.charCodeAt(0) - 97] += 1;
  const odds = [];
  const evens = [];
  for (const count of counts) {
    if (count === 0) continue; // this letter isn't in s
    if (count % 2 === 1) odds.push(count);
    else evens.push(count);
  }
  const differences = [];
  for (const odd of odds) {
    for (const even of evens) {
      const difference = odd - even;
      differences.push(difference);
    }
  }
  return Math.max(...differences);
}
