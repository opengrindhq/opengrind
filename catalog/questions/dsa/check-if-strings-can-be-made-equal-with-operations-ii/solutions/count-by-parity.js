function checkStrings(s1, s2) {
  const balance = [new Array(26).fill(0), new Array(26).fill(0)];
  for (let i = 0; i < s1.length; i++) {
    const group = i % 2;
    const add = s1.charCodeAt(i) - 97;
    const take = s2.charCodeAt(i) - 97;
    balance[group][add] += 1;
    balance[group][take] -= 1;
  }
  return balance.every((counts) => counts.every((count) => count === 0));
}
