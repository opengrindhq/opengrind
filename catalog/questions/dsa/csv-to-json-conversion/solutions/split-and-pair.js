function csvToJson(text) {
    const pieces = text.split("\n");
    const lines = [];
    for (const piece of pieces) {
        if (piece !== "") lines.push(piece);
    }

    const header = lines[0].split(",");
    const objects = [];
    for (const row of lines.slice(1)) {
        const values = row.split(",");
        const pairs = [];
        for (let c = 0; c < header.length; c++) {
            const key = header[c];
            const value = values[c];
            pairs.push(`"${key}":"${value}"`);
        }
        objects.push("{" + pairs.join(",") + "}");
    }
    return "[" + objects.join(",") + "]";
}
