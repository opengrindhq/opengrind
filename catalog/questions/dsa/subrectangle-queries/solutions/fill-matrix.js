class SubrectangleQueries {
  constructor(rectangle) {
    this.grid = rectangle.map((row) => row.slice());
  }

  updateSubrectangle(row1, col1, row2, col2, newValue) {
    for (let r = row1; r <= row2; r++) {
      for (let c = col1; c <= col2; c++) this.grid[r][c] = newValue;
    }
  }

  getValue(row, col) {
    return this.grid[row][col];
  }
}
