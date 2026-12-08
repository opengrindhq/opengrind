function checkStrings(s1, s2) {
  const balance = [new Array(26).fill(0), new Array(26).fill(0)];
  for (let i = 0; i < s1.length; i++) {
    const group = balance[i % 2];
    group[s1.charCodeAt(i) - 97] += 1;
    group[s2.charCodeAt(i) - 97] -= 1;
  }
  return balance.every((group) => group.every((count) => count === 0));
}
