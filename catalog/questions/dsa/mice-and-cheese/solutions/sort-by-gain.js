function miceAndCheese(reward1, reward2, k) {
  // Let the second mouse eat everything, and note what each cheese would gain by switching.
  let allSecond = 0;
  const gains = [];
  for (let i = 0; i < reward1.length; i++) {
    const a = reward1[i];
    const b = reward2[i];
    allSecond += b;
    const gain = a - b;
    gains.push(gain);
  }
  // Then switch the k cheeses with the biggest gains.
  const biggest = [...gains].sort((x, y) => y - x);
  let total = allSecond;
  for (let j = 0; j < k; j++) {
    const taken = biggest[j];
    total += taken;
  }
  return total;
}
