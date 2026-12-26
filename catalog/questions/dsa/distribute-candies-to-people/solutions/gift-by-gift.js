function distributeCandies(candies, numPeople) {
    const result = new Array(numPeople).fill(0);
    let gift = 1;
    let person = 0;
    while (candies > 0) {
        // The amount is the gift size, or the candies left if that is less.
        const amount = Math.min(gift, candies);
        result[person] += amount;
        candies -= amount;
        gift++;
        person = (person + 1) % numPeople;
    }
    return result;
}
