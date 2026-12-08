function squareIsWhite(coordinates) {
    const column = coordinates.charCodeAt(0) - "a".charCodeAt(0) + 1;
    const row = Number(coordinates[1]);
    return (column + row) % 2 === 1;
}
