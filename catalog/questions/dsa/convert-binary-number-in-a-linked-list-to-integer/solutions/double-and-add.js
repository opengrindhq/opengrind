function getDecimalValue(head) {
    let value = 0;
    for (let node = head; node !== null; node = node.next) {
        const bit = node.val;
        const doubled = value * 2;  // every bit read so far moves one place left
        value = doubled + bit;
    }
    return value;
}
