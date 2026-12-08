class SnakeGame {
    constructor(width, height, food) {
        this.width = width;
        this.height = height;
        this.food = food.map(f => [f[0], f[1]]);
        this.foodNext = 0;
        this.body = [[0, 0]];
        this.cells = new Set(['0,0']);
        this.score = 0;
        this.over = false;
    }

    move(direction) {
        if (this.over) return -1;
        const steps = {U: [-1, 0], D: [1, 0], L: [0, -1], R: [0, 1]};
        const [dr, dc] = steps[direction];
        const head = this.body[0];
        const r = head[0] + dr, c = head[1] + dc;
        if (r < 0 || r >= this.height || c < 0 || c >= this.width) {
            this.over = true;
            return -1;
        }
        const next = this.food[this.foodNext];
        const eats = next !== undefined && next[0] === r && next[1] === c;
        if (!eats) {
            const tail = this.body.pop();
            this.cells.delete(tail[0] + ',' + tail[1]);
        }
        if (this.cells.has(r + ',' + c)) {
            this.over = true;
            return -1;
        }
        this.body.unshift([r, c]);
        this.cells.add(r + ',' + c);
        if (eats) {
            this.foodNext++;
            this.score++;
        }
        return this.score;
    }
}
