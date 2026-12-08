function cleanRoom(robot) {
    const steps = [[-1, 0], [0, 1], [1, 0], [0, -1]];
    let facing = 0;
    const face = (d) => {
        while (facing !== d) {
            robot.turnRight();
            facing = (facing + 1) % 4;
        }
    };
    const seen = new Set(['0,0']);
    robot.clean();
    const stack = [[0, 0, 0]];  // row, col, next direction to try
    const entered = [];  // the direction taken into each cell on the stack, except the first
    while (stack.length > 0) {
        const frame = stack[stack.length - 1];
        if (frame[2] === 4) {
            stack.pop();
            if (entered.length > 0) {
                face((entered.pop() + 2) % 4);
                robot.move();
            }
            continue;
        }
        const d = frame[2]++;
        const r = frame[0] + steps[d][0];
        const c = frame[1] + steps[d][1];
        if (seen.has(`${r},${c}`)) continue;
        face(d);
        if (robot.move()) {
            seen.add(`${r},${c}`);
            robot.clean();
            stack.push([r, c, 0]);
            entered.push(d);
        }
    }
}
