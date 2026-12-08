function finalPrices(prices) {
  const answer = [...prices];
  const waiting = [];
  for (let j = 0; j < prices.length; j++) {
    while (waiting.length && prices[waiting[waiting.length - 1]] >= prices[j]) {
      const i = waiting.pop();
      answer[i] = prices[i] - prices[j];
    }
    waiting.push(j);
  }
  return answer;
}
