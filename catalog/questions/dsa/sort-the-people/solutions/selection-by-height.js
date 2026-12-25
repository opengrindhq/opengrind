function sortPeople(names, heights) {
    const remaining = names.map((_, i) => i);  // the positions of the people not placed yet
    const result = [];
    while (remaining.length > 0) {
        let tallest = remaining[0];
        for (const i of remaining) {
            if (heights[i] > heights[tallest]) tallest = i;
        }
        remaining.splice(remaining.indexOf(tallest), 1);
        result.push(names[tallest]);
    }
    return result;
}
