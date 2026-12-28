class Robot {
    constructor(width, height) {
        this.right = width - 1;
        this.top = height - 1;
        this.loop = 2 * (width + height) - 4;  // the number of border cells
        // The step count at three of the corners, in walking order.
        this.corner1 = this.right;
        this.corner2 = this.corner1 + this.top;
        this.corner3 = this.corner2 + this.right;
        this.s = 0;  // steps taken around the border; 0 is the start cell
        this.moved = false;
    }

    step(num) {
        const total = this.s + num;
        this.s = total % this.loop;
        this.moved = true;
    }

    locate() {
        const { right, top, corner1, corner2, corner3, s } = this;
        if (s === 0) return { pos: [0, 0], facing: this.moved ? "South" : "East" };
        if (s <= corner1) return { pos: [s, 0], facing: "East" };
        if (s <= corner2) {
            const past = s - corner1;
            return { pos: [right, past], facing: "North" };
        }
        if (s <= corner3) {
            const past = s - corner2;
            return { pos: [right - past, top], facing: "West" };
        }
        const past = s - corner3;
        return { pos: [0, top - past], facing: "South" };
    }

    getPos() {
        return this.locate().pos;
    }

    getDir() {
        return this.locate().facing;
    }
}
