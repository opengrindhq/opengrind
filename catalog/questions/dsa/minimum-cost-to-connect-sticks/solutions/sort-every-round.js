function connectSticks(sticks) {
    let pile = [...sticks];
    let total = 0;
    while (pile.length > 1) {
        const ordered = [...pile].sort((x, y) => x - y); // the whole pile again, shortest first
        const shorter = ordered[0];
        const longer = ordered[1];
        const joined = shorter + longer;
        total += joined;
        pile = [...ordered.slice(2), joined];
    }
    return total;
}
