function sortPeople(names, heights) {
    const order = names.map((_, i) => i);
    order.sort((a, b) => heights[b] - heights[a]);
    return order.map(i => names[i]);
}
