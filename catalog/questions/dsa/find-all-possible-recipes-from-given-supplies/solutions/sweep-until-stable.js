function findAllRecipes(recipes, ingredients, supplies) {
    const needs = new Map(recipes.map((dish, i) => [dish, ingredients[i]]));
    const have = new Set(supplies);
    const made = [];
    let todo = recipes;
    let changed = true;
    while (changed) {
        const took = []; // what this sweep makes
        const skipped = []; // what this sweep checks and has to leave for the next one
        for (const dish of todo) {
            if (needs.get(dish).every((item) => have.has(item))) {
                have.add(dish);
                made.push(dish);
                took.push(dish);
            } else {
                skipped.push(dish);
            }
        }
        todo = skipped;
        changed = took.length > 0; // a sweep that makes nothing means no later sweep can either
    }
    return made;
}
