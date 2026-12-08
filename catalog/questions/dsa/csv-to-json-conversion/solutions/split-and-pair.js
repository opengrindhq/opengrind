function csvToJson(text) {
    const lines = text.split("\n").filter(line => line !== "");
    const header = lines[0].split(",");
    const objects = [];
    for (const line of lines.slice(1)) {
        const values = line.split(",");
        const pairs = header.map((key, c) => `"${key}":"${values[c]}"`);
        objects.push("{" + pairs.join(",") + "}");
    }
    return "[" + objects.join(",") + "]";
}
