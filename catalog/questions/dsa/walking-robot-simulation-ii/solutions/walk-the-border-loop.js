class Robot {
    constructor(width, height) {
        this.w = width;
        this.h = height;
        this.loop = 2 * (width + height) - 4;  // the number of border cells
        this.s = 0;  // steps taken around the border; 0 is the start cell
        this.moved = false;
    }

    step(num) {
        this.s = (this.s + num) % this.loop;
        this.moved = true;
    }

    locate() {
        const { w, h, s } = this;
        if (s === 0) return { pos: [0, 0], dir: this.moved ? "South" : "East" };
        if (s <= w - 1) return { pos: [s, 0], dir: "East" };
        if (s <= w + h - 2) return { pos: [w - 1, s - (w - 1)], dir: "North" };
        if (s <= 2 * w + h - 3) return { pos: [w - 1 - (s - (w + h - 2)), h - 1], dir: "West" };
        return { pos: [0, h - 1 - (s - (2 * w + h - 3))], dir: "South" };
    }

    getPos() {
        return this.locate().pos;
    }

    getDir() {
        return this.locate().dir;
    }
}
