function countAsterisks(s) {
    let inside = false;
    let count = 0;
    for (const ch of s) {
        if (ch === "|") {
            inside = !inside;
        } else if (ch === "*" && !inside) {
            count++;
        }
    }
    return count;
}
