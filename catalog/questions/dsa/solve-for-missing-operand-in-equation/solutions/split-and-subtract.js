function solveMissing(equations) {
    return equations.map((eq) => {
        const [left, right] = eq.split('=');
        const [a, b] = left.split('+');
        const total = Number(right);
        return a === 'x' ? total - Number(b) : total - Number(a);
    });
}
