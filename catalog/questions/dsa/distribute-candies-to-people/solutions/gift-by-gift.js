function distributeCandies(candies, numPeople) {
    const result = new Array(numPeople).fill(0);
    let gift = 1;
    let person = 0;
    while (candies > 0) {
        // The last gift is cut short when fewer candies are left than the gift size.
        const amount = Math.min(gift, candies);
        result[person] += amount;
        candies -= amount;
        gift++;
        person = (person + 1) % numPeople;
    }
    return result;
}
