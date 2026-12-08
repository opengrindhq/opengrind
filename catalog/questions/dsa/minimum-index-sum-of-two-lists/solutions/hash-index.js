function findRestaurant(list1, list2) {
    const position = new Map();
    list1.forEach((name, i) => position.set(name, i));
    let best = Infinity;
    let result = [];
    list2.forEach((name, j) => {
        if (!position.has(name)) return;
        const total = position.get(name) + j;
        if (total < best) {
            best = total;
            result = [name];
        } else if (total === best) {
            result.push(name);
        }
    });
    return result;
}
