function countCharacters(s) {
    let rest = s;
    let count = 0;
    while (rest !== "") {
        rest = rest.slice(1);  // the string without its first character
        count++;
    }
    return count;
}
