class FoodRatings {
    /**
     * @param {string[]} foods
     * @param {string[]} cuisines
     * @param {number[]} ratings
     */
    constructor(foods, cuisines, ratings) {
        this.rating = new Map();
        this.foodsIn = new Map();
        for (let i = 0; i < foods.length; i++) {
            this.rating.set(foods[i], ratings[i]);
            if (!this.foodsIn.has(cuisines[i])) this.foodsIn.set(cuisines[i], []);
            this.foodsIn.get(cuisines[i]).push(foods[i]);
        }
    }

    changeRating(food, newRating) {
        this.rating.set(food, newRating);
    }

    highestRated(cuisine) {
        let best = null;
        for (const food of this.foodsIn.get(cuisine)) {
            if (best === null) {
                best = food;
                continue;
            }
            const r = this.rating.get(food), b = this.rating.get(best);
            if (r > b || (r === b && food < best)) best = food;
        }
        return best;
    }
}
