function isRectangleCover(rectangles) {
    let area = 0;
    let left = Infinity, bottom = Infinity, right = -Infinity, top = -Infinity;
    const vertices = new Set();
    const toggle = (x, y) => {
        const key = `${x},${y}`;
        if (vertices.has(key)) vertices.delete(key);
        else vertices.add(key);
    };
    for (const [x1, y1, x2, y2] of rectangles) {
        area += (x2 - x1) * (y2 - y1);
        left = Math.min(left, x1);
        bottom = Math.min(bottom, y1);
        right = Math.max(right, x2);
        top = Math.max(top, y2);
        // A corner seen an even number of times drops out; in an exact fill only the box's four outer corners stay.
        toggle(x1, y1);
        toggle(x1, y2);
        toggle(x2, y1);
        toggle(x2, y2);
    }
    const boxArea = (right - left) * (top - bottom);
    if (area !== boxArea) return false;
    const outer = new Set([`${left},${bottom}`, `${left},${top}`, `${right},${bottom}`, `${right},${top}`]);
    if (vertices.size !== outer.size) return false;
    for (const key of outer) {
        if (!vertices.has(key)) return false;
    }
    return true;
}
