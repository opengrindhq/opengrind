function getDecimalValue(head) {
    let length = 0;
    for (let node = head; node !== null; node = node.next) {
        length += 1;
    }
    let value = 0;
    let after = length;
    for (let node = head; node !== null; node = node.next) {
        after -= 1;  // how many nodes come after this one
        const place = 2 ** after;
        const bit = node.val;
        const adds = bit * place;
        value += adds;
    }
    return value;
}
