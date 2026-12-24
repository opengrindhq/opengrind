// JavaScript has no built-in heap, so this keeps a small binary heap of entries, best entry first.
function before(a, b) {
    return a.rating > b.rating || (a.rating === b.rating && a.name < b.name);
}

class Heap {
    constructor() {
        this.items = [];
    }

    peek() {
        return this.items[0];
    }

    push(entry) {
        const h = this.items;
        h.push(entry);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!before(h[i], h[parent])) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    pop() {
        const h = this.items;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let best = i;
                if (l < h.length && before(h[l], h[best])) best = l;
                if (r < h.length && before(h[r], h[best])) best = r;
                if (best === i) break;
                [h[best], h[i]] = [h[i], h[best]];
                i = best;
            }
        }
        return top;
    }
}

class FoodRatings {
    /**
     * @param {string[]} foods
     * @param {string[]} cuisines
     * @param {number[]} ratings
     */
    constructor(foods, cuisines, ratings) {
        this.rating = new Map();
        this.cuisineOf = new Map();
        this.heaps = new Map();
        for (let i = 0; i < foods.length; i++) {
            this.rating.set(foods[i], ratings[i]);
            this.cuisineOf.set(foods[i], cuisines[i]);
            this.heapFor(cuisines[i]).push({rating: ratings[i], name: foods[i]});
        }
    }

    heapFor(cuisine) {
        if (!this.heaps.has(cuisine)) this.heaps.set(cuisine, new Heap());
        return this.heaps.get(cuisine);
    }

    changeRating(food, newRating) {
        this.rating.set(food, newRating);
        this.heapFor(this.cuisineOf.get(food)).push({rating: newRating, name: food});
    }

    highestRated(cuisine) {
        const heap = this.heapFor(cuisine);
        let top = heap.peek();
        let now = this.rating.get(top.name);
        // An entry is out of date when its food has a different rating now.
        while (top.rating !== now) {
            heap.pop();
            top = heap.peek();
            now = this.rating.get(top.name);
        }
        return top.name;
    }
}
