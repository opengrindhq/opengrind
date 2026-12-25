function decode(encoded, first) {
    const arr = [first];
    for (let i = 0; i < encoded.length; i++) {
        // x is previous ^ element, so XORing it with previous leaves element.
        const x = encoded[i];
        const previous = arr[arr.length - 1];
        const element = previous ^ x;
        arr.push(element);
    }
    return arr;
}
