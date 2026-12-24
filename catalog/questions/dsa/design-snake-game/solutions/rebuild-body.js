class SnakeGame {
    constructor(width, height, food) {
        this.width = width;
        this.height = height;
        this.food = food;
        this.nextFood = 0;
        this.body = [[0, 0]];
        this.score = 0;
        this.over = false;
    }

    move(direction) {
        if (this.over) return -1;
        const steps = {U: [-1, 0], D: [1, 0], L: [0, -1], R: [0, 1]};
        const [dr, dc] = steps[direction];
        const r = this.body[0][0] + dr, c = this.body[0][1] + dc;
        if (r < 0 || r >= this.height || c < 0 || c >= this.width) {
            this.over = true;
            return -1;
        }
        const next = this.food[this.nextFood];
        const eats = next !== undefined && next[0] === r && next[1] === c;
        const rest = eats ? this.body : this.body.slice(0, -1);
        if (rest.some(cell => cell[0] === r && cell[1] === c)) {
            this.over = true;
            return -1;
        }
        this.body = [[r, c], ...rest];
        if (eats) {
            this.nextFood++;
            this.score++;
        }
        return this.score;
    }
}
