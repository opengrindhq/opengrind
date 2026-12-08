function hollowRectangle(height, breadth) {
    const rows = [];
    for (let r = 0; r < height; r++) {
        if (r === 0 || r === height - 1 || breadth === 1) {
            rows.push("*".repeat(breadth));
        } else {
            rows.push("*" + " ".repeat(breadth - 2) + "*");
        }
    }
    return rows;
}
