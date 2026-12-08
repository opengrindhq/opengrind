function cleanRoom(robot) {
    const steps = [[-1, 0], [0, 1], [1, 0], [0, -1]];
    const seen = new Set();
    const goBack = () => {
        robot.turnRight();
        robot.turnRight();
        robot.move();
        robot.turnRight();
        robot.turnRight();
    };
    const visit = (row, col, facing) => {
        seen.add(`${row},${col}`);
        robot.clean();
        for (let i = 0; i < 4; i++) {
            const d = (facing + i) % 4;
            const r = row + steps[d][0];
            const c = col + steps[d][1];
            if (!seen.has(`${r},${c}`) && robot.move()) {
                visit(r, c, d);
                goBack();
            }
            robot.turnRight();
        }
    };
    visit(0, 0, 0);
}
