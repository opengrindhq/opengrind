function canTransform(source, target) {
    if (source.length !== target.length) return false;
    const needed = new Array(26).fill(-1);
    for (let i = 0; i < source.length; i++) {
        const a = source.charCodeAt(i) - 97, b = target.charCodeAt(i) - 97;
        if (needed[a] === -1) needed[a] = b;
        else if (needed[a] !== b) return false;
    }
    if (source === target) return true;
    const used = new Set(target);
    const spare = 26 - used.size;
    return spare > 0;
}
