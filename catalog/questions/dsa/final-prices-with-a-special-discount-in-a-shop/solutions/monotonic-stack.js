function finalPrices(prices) {
  const answer = [...prices];
  const waiting = [];
  for (let j = 0; j < prices.length; j++) {
    const price = prices[j];
    while (waiting.length && prices[waiting[waiting.length - 1]] >= price) {
      const i = waiting.pop();
      const pay = prices[i] - price;
      answer[i] = pay;
    }
    waiting.push(j);
  }
  return answer;
}
