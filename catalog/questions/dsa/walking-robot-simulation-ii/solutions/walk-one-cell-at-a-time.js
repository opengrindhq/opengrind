const DIRS = [[1, 0], [0, 1], [-1, 0], [0, -1]];  // East, North, West, South: counterclockwise order
const NAMES = ["East", "North", "West", "South"];

class Robot {
    constructor(width, height) {
        this.w = width;
        this.h = height;
        this.x = 0;
        this.y = 0;
        this.d = 0;
    }

    step(num) {
        for (let i = 0; i < num; i++) {
            let [dx, dy] = DIRS[this.d];
            const aheadX = this.x + dx;
            const aheadY = this.y + dy;
            if (aheadX < 0 || aheadX >= this.w || aheadY < 0 || aheadY >= this.h) {
                this.d = (this.d + 1) % 4;  // blocked: turn, then take the step the new way
                [dx, dy] = DIRS[this.d];
            }
            this.x += dx;
            this.y += dy;
        }
    }

    getPos() {
        return [this.x, this.y];
    }

    getDir() {
        return NAMES[this.d];
    }
}
