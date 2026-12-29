function substringInRotation(s, t) {
    const n = s.length, m = t.length;
    for (let start = 0; start < n; start++) {
        // The rotation that begins at letter `start` of s.
        const front = s.slice(0, start);
        const rest = s.slice(start);
        const rotation = rest + front;
        const window = rotation.slice(0, m);
        if (window === t) return true;
    }
    return false;
}
