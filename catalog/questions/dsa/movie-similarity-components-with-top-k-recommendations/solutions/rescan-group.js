class RecommendationIndex {
    constructor(ratings) {
        this.ratings = ratings;
        this.links = ratings.map(() => []);
    }

    group(start) {
        const seen = new Set([start]);
        let frontier = [start];
        while (frontier.length > 0) {
            // One link further out, leaving out the movies already seen.
            const next = [];
            for (const x of frontier) {
                for (const y of this.links[x]) {
                    if (!seen.has(y)) {
                        seen.add(y);
                        next.push(y);
                    }
                }
            }
            frontier = next;
        }
        return seen;
    }

    addSimilarity(a, b) {
        const group = this.group(a);
        this.links[a].push(b);
        this.links[b].push(a);
        return !group.has(b);
    }

    recommend(movie, k) {
        const group = this.group(movie);
        const others = [...group].filter((m) => m !== movie);
        others.sort((x, y) => this.ratings[y] - this.ratings[x] || x - y);
        return others.slice(0, k);
    }
}
