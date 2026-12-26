function multisetCheck(a, b, c) {
    const all = [...(a + b)].sort().join('');
    const sortedC = [...c].sort().join('');
    return all === sortedC ? 'YES' : 'NO';
}
