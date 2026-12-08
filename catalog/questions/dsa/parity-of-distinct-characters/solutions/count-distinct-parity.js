function goodStrings(strings) {
    return strings.map(s => (new Set(s).size % 2 === s.length % 2 ? 1 : 0));
}
