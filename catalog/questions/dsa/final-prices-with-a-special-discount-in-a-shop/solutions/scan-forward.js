function finalPrices(prices) {
  const answer = [];
  for (let i = 0; i < prices.length; i++) {
    const p = prices[i];
    let discount = 0;
    for (let j = i + 1; j < prices.length; j++) {
      if (prices[j] <= p) {
        discount = prices[j];
        break;
      }
    }
    const pay = p - discount;
    answer.push(pay);
  }
  return answer;
}
