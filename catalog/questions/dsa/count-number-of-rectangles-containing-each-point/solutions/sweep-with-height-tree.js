function countRectangles(rectangles, points) {
    const top = 100;  // heights are at most 100
    const tree = new Array(top + 1).fill(0);  // a Fenwick tree: how many added rectangles have each height

    const byLength = rectangles.map((_, i) => i).sort((a, b) => rectangles[b][0] - rectangles[a][0]);
    const byX = points.map((_, j) => j).sort((a, b) => points[b][0] - points[a][0]);

    const result = new Array(points.length).fill(0);
    let k = 0, joined = 0;
    for (const j of byX) {
        const [x, y] = points[j];
        while (k < byLength.length && rectangles[byLength[k]][0] >= x) {
            for (let h = rectangles[byLength[k]][1]; h <= top; h += h & -h) tree[h]++;
            joined++;
            k++;
        }
        let lower = 0;  // joined, but below the point's y
        for (let p = y - 1; p > 0; p -= p & -p) lower += tree[p];
        result[j] = joined - lower;
    }
    return result;
}
