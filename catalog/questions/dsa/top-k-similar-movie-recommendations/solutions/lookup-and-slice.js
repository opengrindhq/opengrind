function topKRecommendations(similar, clicked, k) {
    return similar[clicked].slice(0, k);
}
