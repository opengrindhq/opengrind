function distributeCandies(candies, numPeople) {
    const result = new Array(numPeople).fill(0);
    let person = 0;
    let gift = 1;
    let givenInGift = 0;
    for (let i = 0; i < candies; i++) {
        result[person] += 1;
        givenInGift++;
        if (givenInGift === gift) {
            // The gift is complete: move to the next person, with a gift one candy bigger.
            givenInGift = 0;
            gift++;
            person = (person + 1) % numPeople;
        }
    }
    return result;
}
