function findAllRecipes(recipes, ingredients, supplies) {
    const missing = new Map();
    const neededBy = new Map();
    recipes.forEach((dish, i) => {
        missing.set(dish, ingredients[i].length);
        for (const item of ingredients[i]) {
            if (!neededBy.has(item)) neededBy.set(item, []);
            neededBy.get(item).push(dish);
        }
    });
    const ready = [...supplies];
    const made = [];
    for (let head = 0; head < ready.length; head++) {
        for (const dish of neededBy.get(ready[head]) || []) {
            const left = missing.get(dish) - 1;
            missing.set(dish, left);
            if (left === 0) {
                made.push(dish);
                ready.push(dish);
            }
        }
    }
    return made;
}
