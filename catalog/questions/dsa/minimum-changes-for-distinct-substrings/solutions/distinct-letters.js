function minChanges(s) {
    if (s.length > 26) return -1;
    return s.length - new Set(s).size;
}
