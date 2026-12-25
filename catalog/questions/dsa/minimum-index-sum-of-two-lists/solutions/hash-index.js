function findRestaurant(list1, list2) {
    const position = new Map();
    for (let i = 0; i < list1.length; i++) position.set(list1[i], i);
    let best = Infinity;
    let result = [];
    for (let j = 0; j < list2.length; j++) {
        const name = list2[j];
        const i = position.has(name) ? position.get(name) : -1;
        if (i < 0) continue;
        const total = i + j;
        if (total < best) {
            best = total;
            result = [name];
        } else if (total === best) {
            result.push(name);
        }
    }
    return result;
}
