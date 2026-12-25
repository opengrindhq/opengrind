function numTilePossibilities(tiles) {
    const left = new Map();
    for (const letter of tiles) left.set(letter, (left.get(letter) || 0) + 1);

    // Count every row that starts with this prefix and is longer than it.
    function extend(prefix) {
        let total = 0;
        for (const letter of left.keys()) {  // each letter once, however many tiles of it are left
            if (left.get(letter) > 0) {
                const row = prefix + letter;
                left.set(letter, left.get(letter) - 1);
                total += 1 + extend(row);
                left.set(letter, left.get(letter) + 1);  // put the tile back
            }
        }
        return total;
    }

    return extend("");
}
