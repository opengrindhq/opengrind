function findRestaurant(list1, list2) {
    let best = Infinity;
    let result = [];
    for (let i = 0; i < list1.length; i++) {
        const first = list1[i];
        for (let j = 0; j < list2.length; j++) {
            const second = list2[j];
            if (first !== second) continue;
            const total = i + j;
            if (total < best) {
                best = total;
                result = [first];
            } else if (total === best) {
                result.push(first);
            }
        }
    }
    return result;
}
