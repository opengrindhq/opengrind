function decode(encoded, first) {
    const res = [first];
    for (let i = 0; i < encoded.length; i++) {
        res.push(res[res.length - 1] ^ encoded[i]);
    }
    return res;
}
