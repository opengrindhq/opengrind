function miceAndCheese(reward1, reward2, k) {
  let total = 0;
  const gain = [];
  for (let i = 0; i < reward1.length; i++) {
    total += reward2[i];
    gain.push(reward1[i] - reward2[i]);
  }
  gain.sort((a, b) => b - a);
  for (let i = 0; i < k; i++) total += gain[i];
  return total;
}
