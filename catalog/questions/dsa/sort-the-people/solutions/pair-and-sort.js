function sortPeople(names, heights) {
    const pairs = heights.map((height, i) => [height, names[i]]);
    pairs.sort((a, b) => b[0] - a[0]);  // the height decides the place, and the name moves with it
    const result = pairs.map(([, name]) => name);
    return result;
}
