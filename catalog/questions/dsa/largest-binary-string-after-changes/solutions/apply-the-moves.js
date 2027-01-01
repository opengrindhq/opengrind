function maximumBinaryString(binary) {
    const cells = binary.split("");
    // Where the zero we are keeping stands now. -1 until we meet one.
    let lone = -1;
    for (let i = 0; i < cells.length; i++) {
        if (cells[i] === "1") {
            continue;
        }
        if (lone === -1) {
            lone = i;
            continue;
        }
        // Step this zero left, one 10 -> 01 at a time, until it touches the kept zero.
        for (let left = i - 1; left > lone; left--) {
            replace(cells, left, "01");
        }
        // Now they are a 00 pair. Make it 10, and the kept zero is one place further right.
        replace(cells, lone, "10");
        lone++;
    }
    return cells.join("");
}

function replace(chars, left, pair) {
    chars[left] = pair[0];
    chars[left + 1] = pair[1];
}
