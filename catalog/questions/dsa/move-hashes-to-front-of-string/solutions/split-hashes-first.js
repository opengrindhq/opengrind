function moveHashesToFront(text) {
    let front = '', rest = '';
    for (const c of text) {
        if (c === '#') front += c;
        else rest += c;
    }
    return front + rest;
}
